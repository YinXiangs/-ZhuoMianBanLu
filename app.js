"use strict";
const sha256="586837a6ca8dd6722eb20e890f099b4b9d9f85655674b2bc4abd50442e9b9f23";
const setting=window.HEYIN_CONFIG, catalog=window.HEYIN_ASSETS;
const releases=[
 ["2.4.0","安装时配置翻唱组件，提供完整包和两种联网包"],
 ["2.3.9.1","修复聊天框全屏切换与窗口缩放"],
 ["2.3.9","更新禾音图标与安装进度显示"],
 ["2.3.8","支持将当前对话配音用作翻唱参考"],
 ["2.3.7","翻唱工具自动配置与伴奏混音兼容性改进"],
 ["2.3.6","新增 RVC 翻唱、歌曲上传与成品回放"],
 ["2.3.5","禾音桌面伴侣基础版本"]
];
function validRepo(s){return typeof s==="string" && /^[a-z0-9][a-z0-9-]*\/[a-z0-9_.-]+$/i.test(s) && !/\/\.{1,2}$/.test(s) && s.length<=255;}
function detectRepo(host,path,configured){
 if(validRepo(configured))return configured;
 const match=/^([a-z0-9-]+)\.github\.io$/i.exec(host);
 if(!match)return "";
 const first=path.split("/").filter(Boolean)[0];
 const value=match[1]+"/"+(!first||first==="index.html"?host:first);
 return validRepo(value)?value:"";
}
const repo=detectRepo(location.hostname,location.pathname,setting.repository);
function fileUrl(key){
 const asset=catalog[key];if(!asset)return "";
 if(repo)return "https://github.com/"+repo+"/releases/download/"+asset.tag+"/"+asset.name;
 const id=setting.privateFiles?.[key];
 return id?"https://chatgpt.com/library?file_id="+encodeURIComponent(id)+"&account_id=personal":"";
}
const ico=(s)=>'<svg aria-hidden="true"><use href="#'+s+'"></use></svg>';
const modal=document.getElementById("modal"),body=document.getElementById("body");
function linkFiles(scope){
 scope.querySelectorAll("[data-file]").forEach(link=>{
  const href=fileUrl(link.dataset.file);
  if(href){link.href=href;if(!repo){link.target="_blank";link.rel="noopener";}}
  else {link.href="#";link.addEventListener("click",e=>{e.preventDefault();openPanel("setup");});}
 });
}
function hashBox(){return '<div class="hash"><div>完整 ZIP · SHA-256 <button id="copy">复制</button></div><code>'+sha256+'</code></div>';}
function openPanel(view){
 const heading=document.getElementById("dt");
 if(view==="parts"){
  heading.textContent="手动分卷下载";
  body.innerHTML='<p>把 14 个 ZIP 保存到同一个文件夹。第 12 卷内含合并程序和该卷数据。</p><div class="partgrid">'+Array.from({length:14},(_,i)=>{
   const n=i+1,k="part"+n;
   return '<a data-file="'+k+'"><b>第 '+String(n).padStart(2,"0")+' 卷'+(n===12?' · 合并入口':'')+'</b><small>'+Math.round(catalog[k].bytes/1048576)+' MiB</small></a>';
  }).join("")+'</div><p>下载齐后，只解压第 12 卷，双击其中的「合并完整安装包.exe」。</p>'+hashBox();
 }else if(view==="setup"){
  heading.textContent="连接 GitHub Releases";
  body.innerHTML='<p>部署到 GitHub Pages 后，下载按钮会自动使用当前仓库的 Releases。在本地或自定义域名下，可在 config.js 中填写“用户名/仓库名”。</p>';
 }else{
  heading.textContent="获取完整安装包";
  const online=!!repo;
  body.innerHTML='<p>Windows x64 · 6,170,147,175 字节 · 共 14 卷</p>'+
   (online?'<ol><li>下载并全部解压小工具，双击 HeyinDownload.exe。</li><li>选择至少还剩 7.2 GB 空间的位置，工具会逐卷下载、合并并校验。</li><li>若中断，重新运行并选择同一个文件名，即可从上一个完整分卷继续。</li></ol><div class="actions"><button class="primary" id="helper">'+ico("down")+'下载自动合并工具</button><button class="secondary" data-panel="parts">手动分卷下载</button></div><p id="status" role="status"></p>':
   '<ol><li>下载全部 14 卷，放在同一文件夹。</li><li>只解压第 12 卷，打开解压出的文件夹。</li><li>双击「合并完整安装包.exe」，选择至少还剩 6.2 GB 空间的位置，等待校验完成。</li></ol><button class="primary" data-panel="parts">'+ico("layers")+'打开 14 个分卷</button>')+hashBox();
 }
 linkFiles(body);
 const copy=document.getElementById("copy");
 if(copy)copy.onclick=async()=>{try{await navigator.clipboard.writeText(sha256);copy.textContent="已复制";}catch{const range=document.createRange();range.selectNodeContents(body.querySelector("code"));const sel=getSelection();sel.removeAllRanges();sel.addRange(range);copy.textContent="已选中，可复制";}};
 const helper=document.getElementById("helper");if(helper)helper.onclick=downloadHelper;
 if(!modal.open)modal.showModal();modal.scrollTop=0;document.getElementById("close").focus({preventScroll:true});
}
// repo.txt occupies a fixed-size stored ZIP member. Patch only its data and both CRC fields.
function configureHelper(bytes,repository,layout){
 if(!validRepo(repository)||bytes.length!==layout.size)throw Error("工具模板不匹配");
 const payload=new Uint8Array(256).fill(32);payload.set(new TextEncoder().encode(repository));
 let crc=0xffffffff;
 for(const byte of payload){crc^=byte;for(let j=0;j<8;j++)crc=(crc>>>1)^((crc&1)?0xedb88320:0);}
 const view=new DataView(bytes.buffer,bytes.byteOffset,bytes.byteLength);
 if(view.getUint32(layout.localCRC-14,true)!==0x04034b50 || view.getUint32(layout.centralCRC-16,true)!==0x02014b50)throw Error("无法读取工具模板");
 bytes.set(payload,layout.data);view.setUint32(layout.localCRC,(crc^0xffffffff)>>>0,true);view.setUint32(layout.centralCRC,(crc^0xffffffff)>>>0,true);
 return bytes;
}
async function downloadHelper(){
 const status=document.getElementById("status"),btn=document.getElementById("helper");btn.disabled=true;
 try{
  const response=await fetch("./assets/HeyinDownload.zip");if(!response.ok)throw Error();
  const bytes=configureHelper(new Uint8Array(await response.arrayBuffer()),repo,window.HEYIN_LAYOUT);
  const src=URL.createObjectURL(new Blob([bytes],{type:"application/zip"})),a=document.createElement("a");
  a.href=src;a.download="Heyin-2.4.0-Downloader.zip";document.body.append(a);a.click();a.remove();setTimeout(()=>URL.revokeObjectURL(src),60000);
  status.textContent="请在浏览器下载列表中找到 ZIP，全部解压后运行工具。";
 }catch{status.textContent="获取工具失败，请重试或选择手动分卷下载。";}finally{btn.disabled=false;}
}
document.getElementById("versions").innerHTML=releases.map(([v,label],i)=>{
 const size=i===0?"3 款安装包":(catalog[v].bytes/1e6).toFixed(2)+" MB";
 const action=i===0?'<a href="#packages">选择安装包</a>':'<a data-file="'+v+'" aria-label="下载 '+v+' 安装包">'+ico("down")+' 下载</a>';
 return '<div class="row"><b>v'+v+'</b><span>'+label+'</span><small>'+size+'</small>'+action+'</div>';
}).join("");
linkFiles(document);
document.addEventListener("click",e=>{const control=e.target.closest("[data-panel]");if(control)openPanel(control.dataset.panel);});
document.getElementById("close").onclick=()=>modal.close();
modal.addEventListener("click",e=>{if(e.target!==modal)return;const r=modal.getBoundingClientRect();if(e.clientX<r.left||e.clientX>r.right||e.clientY<r.top||e.clientY>r.bottom)modal.close();});

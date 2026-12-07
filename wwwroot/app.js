let selectedFile=null,quality="High";
function send(payload){window.chrome.webview.postMessage(payload)}
window.setSelectedFile=function(path){selectedFile=path;document.querySelector("#addVideo").textContent="✓ "+path.split(/[\\/]/).pop();document.querySelector(".hero h2").textContent="Ваше видео";document.querySelector(".hero-copy p").textContent=path;document.querySelector("#sceneApply").textContent="Установить видеообои ↗";document.querySelector("#sceneApply").onclick=()=>send({action:"apply",scene:false,file:selectedFile,quality});};
document.querySelector("#addVideo").addEventListener("click",()=>send({action:"select"}));
document.querySelector("#sceneApply").addEventListener("click",()=>send({action:"apply",scene:true,quality}));
document.querySelectorAll("#quality button").forEach(button=>button.addEventListener("click",()=>{document.querySelectorAll("#quality button").forEach(b=>b.classList.remove("chosen"));button.classList.add("chosen");quality=button.textContent;}));
document.querySelector("#settingsNav").addEventListener("click",()=>document.querySelector("#settings").scrollIntoView({behavior:"smooth"}));
document.querySelectorAll(".wall-card").forEach(card=>card.addEventListener("click",()=>{document.querySelectorAll(".wall-card").forEach(c=>c.classList.remove("selected"));card.classList.add("selected");}));

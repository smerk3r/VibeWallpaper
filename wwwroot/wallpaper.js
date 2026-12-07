const params=new URLSearchParams(location.search),video=document.querySelector("#video"),canvas=document.querySelector("#scene"),ctx=canvas.getContext("2d");
if(!params.has("scene")){
 const file=params.get("file")||"";
 video.src=file?new URL("file:///"+file.replace(/\\/g,"/")).href:"";
 video.play().catch(()=>{});canvas.style.display="none";
}else{
 video.style.display="none";const quality=params.get("quality")||"High",count=({Low:70,Medium:130,High:220,Ultra:360,"4K":520})[quality]||220;let w=0,h=0,stars=[];
 function resize(){const d=Math.min(devicePixelRatio||1,quality==="4K"?2:1.5);w=innerWidth;h=innerHeight;canvas.width=Math.floor(w*d);canvas.height=Math.floor(h*d);ctx.setTransform(d,0,0,d,0,0);stars=Array.from({length:count},()=>({x:(Math.random()-.5)*w,y:(Math.random()-.5)*h,z:Math.random()*w+1}));}
 function frame(t){ctx.fillStyle="#050914";ctx.fillRect(0,0,w,h);const g=ctx.createRadialGradient(w*.52,h*.5,0,w*.52,h*.5,Math.max(w,h)*.7);g.addColorStop(0,"#26245a");g.addColorStop(.45,"#101b38");g.addColorStop(1,"#050914");ctx.fillStyle=g;ctx.fillRect(0,0,w,h);
 for(const s of stars){s.z-=.7;if(s.z<1){s.z=w;s.x=(Math.random()-.5)*w;s.y=(Math.random()-.5)*h;}const k=220/s.z,x=w/2+s.x*k,y=h/2+s.y*k;if(x<0||x>w||y<0||y>h)continue;ctx.fillStyle="rgba(220,225,255,"+Math.min(1,(1-s.z/w)*1.5)+")";ctx.beginPath();ctx.arc(x,y,Math.max(.4,1.8*k),0,Math.PI*2);ctx.fill();}
 const pulse=.5+.5*Math.sin(t*.00035),planet=ctx.createRadialGradient(w*.42,h*.38,5,w*.5,h*.5,Math.min(w,h)*.23);planet.addColorStop(0,"#e0d5ff");planet.addColorStop(.3,"#9c7ce7");planet.addColorStop(.75,"#373477");planet.addColorStop(1,"#171b43");ctx.fillStyle=planet;ctx.beginPath();ctx.arc(w*.5,h*.5,Math.min(w,h)*(.17+pulse*.004),0,Math.PI*2);ctx.fill();requestAnimationFrame(frame);}
 addEventListener("resize",resize);resize();requestAnimationFrame(frame);
}
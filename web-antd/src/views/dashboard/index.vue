<script setup lang="ts">
import { onMounted, ref } from "vue";
import { EyeOutlined, FileTextOutlined } from "@ant-design/icons-vue";
import http from "@/api/request";

const overview = ref({ todayVisits:0,totalVisits:0,totalArticles:0,totalComments:0 });
const daily = ref<{date:string;count:number}[]>([]);
const province = ref<{name:string;value:number}[]>([]);
const hot = ref<{title:string;views:number}[]>([]);
const recent = ref<{path:string;ip:string;province:string;timestamp:string}[]>([]);
const loading = ref(false);

onMounted(async()=>{
  loading.value=true;
  try{
    const [ov,dv,pd,ha,rv]=await Promise.all([
      http.get("/api/admin/analytics/overview").catch(()=>null),
      http.get("/api/admin/analytics/daily-visits").catch(()=>[]),
      http.get("/api/admin/analytics/province-dist").catch(()=>[]),
      http.get("/api/admin/analytics/hot-articles").catch(()=>[]),
      http.get("/api/admin/analytics/recent-visits").catch(()=>[]),
    ]);
    if(ov)overview.value=ov as any;
    if(dv)daily.value=dv as any;
    if(pd)province.value=pd as any;
    if(ha)hot.value=ha as any;
    if(rv)(recent.value=(rv as any[]).map((r:any)=>({...r,timestamp: (()=>{const parts=r.timestamp.split(" ");const d=new Date(2026,parseInt(parts[0].split("-")[0])-1,parseInt(parts[0].split("-")[1]));d.setHours(parseInt(parts[1].split(":")[0])+8,parseInt(parts[1].split(":")[1]),parseInt(parts[1].split(":")[2]));return d.toLocaleString("zh-CN",{month:"2-digit",day:"2-digit",hour:"2-digit",minute:"2-digit",second:"2-digit"})})()})));
  }finally{loading.value=false;}
});
</script>

<template>
  <div>
    <a-row :gutter="16" style="margin-bottom:16px">
      <a-col :span="6"><a-card><a-statistic title="今日访问" :value="overview.todayVisits" :value-style="{ color: '#3b82f6' }"><template #prefix><EyeOutlined /></template></a-statistic></a-card></a-col>
      <a-col :span="6"><a-card><a-statistic title="总访问量" :value="overview.totalVisits" :value-style="{ color: '#10b981' }"><template #prefix><EyeOutlined /></template></a-statistic></a-card></a-col>
      <a-col :span="6"><a-card><a-statistic title="文章数" :value="overview.totalArticles" :value-style="{ color: '#f97316' }"><template #prefix><FileTextOutlined /></template></a-statistic></a-card></a-col>
      <a-col :span="6"><a-card><a-statistic title="评论数" :value="overview.totalComments" :value-style="{ color: '#8b5cf6' }"><template #prefix><MessageOutlined /></template></a-statistic></a-card></a-col>
    </a-row>
    <a-row :gutter="16">
      <a-col :span="14"><a-card title="近7日访问趋势" :loading="loading" style="margin-bottom:16px">
        <div style="height:260px;display:flex;align-items:flex-end;gap:6px;padding-top:20px">
          <div v-for="d in daily" :key="d.date" style="flex:1;display:flex;flex-direction:column;align-items:center;gap:6px">
            <span style="font-size:11px;color:#999">{{ d.count }}</span>
            <div :style="{ width:'100%', height:Math.min(Math.max(d.count*4,2), 200)+'px', background:'#1a1a1a', borderRadius:'4px 4px 0 0', minHeight:'2px' }" />
            <span style="font-size:10px;color:#bbb">{{ d.date }}</span>
          </div>
        </div>
      </a-card></a-col>
      <a-col :span="10"><a-card title="文章热度 Top 10" :loading="loading" style="margin-bottom:16px">
        <div v-for="(a,i) in hot" :key="i" style="display:flex;align-items:center;padding:8px 0;border-bottom:1px solid #f5f5f5">
          <span style="width:24px;color:#999;font-size:12px;font-weight:600">{{ i+1 }}</span>
          <span style="flex:1;overflow:hidden;text-overflow:ellipsis;white-space:nowrap;font-size:13px">{{ a.title }}</span>
          <span style="color:#999;font-size:11px;margin-left:8px;flex-shrink:0">{{ a.views }} 👁</span>
        </div>
      </a-card></a-col>
    </a-row>
    <a-row :gutter="16">
      <a-col :span="12"><a-card title="地区分布" :loading="loading" style="margin-bottom:16px">
        <div v-for="(p,_i) in province" :key="p.name" style="display:flex;align-items:center;gap:10px;padding:5px 0">
          <span style="width:60px;font-size:12px;color:#666;text-align:right;flex-shrink:0">{{ p.name||'未知' }}</span>
          <div style="flex:1;height:16px;background:#f0f0f0;border-radius:3px;overflow:hidden">
            <div :style="{ width:(p.value/(province[0]?.value||1)*100)+'%',height:'100%',background:'#1a1a1a',borderRadius:'3px' }" />
          </div>
          <span style="width:32px;font-size:12px;color:#999;flex-shrink:0">{{ p.value }}</span>
        </div>
      </a-card></a-col>
      <a-col :span="12"><a-card title="最近访问记录" :loading="loading" style="margin-bottom:16px">
        <a-table :columns="[{title:'路径',dataIndex:'path',ellipsis:true},{title:'IP',dataIndex:'ip',width:130},{title:'时间',dataIndex:'timestamp',width:120, customRender:({text}:any)=>text}]" :data-source="recent" :pagination="false" size="small" row-key="id" :scroll="{y:240}" />
      </a-card></a-col>
    </a-row>
  </div>
</template>

<script setup lang="ts">
import zhCN from 'ant-design-vue/es/locale/zh_CN';
</script>
<template>
  <a-config-provider :locale="zhCN" :theme="{ token: { colorPrimary: '#7c3aed' } }">
    <router-view />
  </a-config-provider>
</template>

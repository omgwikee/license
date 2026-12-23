<script setup>
// Каркас приложения: шапка снаружи, страницы внутри router-view.
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <AppHeader />
  <router-view />
</template>

<style>
body {
  margin: 0;
  font-family: system-ui, -apple-system, 'Segoe UI', Roboto, sans-serif;
  color: #1f2937;
  background: #ffffff;
}
</style>

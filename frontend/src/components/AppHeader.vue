<script setup>
// Шапка одна на всё приложение. Меню — router-link, адрес меняется в строке браузера.
</script>

<template>
  <header class="header">
    <strong>Учёт заявок на лицензии ПО</strong>
    <nav class="nav">
      <router-link to="/">Список</router-link>
      <router-link to="/new">Создать</router-link>
      <router-link to="/login">Вход</router-link>
    </nav>
  </header>
</template>

<style scoped>
.header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 8px;
  padding: 12px 20px;
  border-bottom: 1px solid #d0d4dc;
}
.nav {
  display: flex;
  gap: 14px;
}
.nav a {
  text-decoration: none;
  color: #1f2937;
  padding: 4px 10px;
  border-radius: 6px;
}
.nav a.router-link-active {
  background: #e6ebf2;
  font-weight: 600;
}
</style>

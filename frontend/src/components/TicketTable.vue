<script setup>
// Таблица только рисует то, что ей передали через props.
// Своего массива нет, копию props не создаёт.
// Пользовательский текст выводится ТОЛЬКО через интерполяцию {{ }} (ЛР11, XSS):
// опасный HTML в описании виден как текст, скрипт не выполняется.
defineProps({
  items: { type: Array, required: true }
})
</script>

<template>
  <table>
    <thead>
      <tr>
        <th>Номер</th>
        <th>Программный продукт</th>
        <th>Тема</th>
        <th>Описание</th>
        <th>Статус</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.number }}</td>
        <td>{{ item.productId }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.description }}</td>
        <td><span class="badge" :class="'status-' + item.status">{{ item.status }}</span></td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
table {
  width: 100%;
  border-collapse: collapse;
}
th,
td {
  border: 1px solid #d0d4dc;
  padding: 8px 10px;
  text-align: left;
}
th {
  background: #f2f4f8;
}
.badge {
  padding: 2px 8px;
  border-radius: 10px;
  font-size: 0.9em;
}
.status-New {
  background: #e3f0e3;
}
.status-InProgress {
  background: #fff2d9;
}
.status-Closed {
  background: #dfe7f3;
}
.status-Cancelled {
  background: #f3dfdf;
}
</style>

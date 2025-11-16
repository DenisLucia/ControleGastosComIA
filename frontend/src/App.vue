<template>
  <div id="app" class="app-container">
    <header>
      <h1>ControleGastos</h1>
    </header>
    <main>
      <router-view />
    </main>
  </div>
</template>

<script>
export default {
  name: 'App'
}
</script>

<style>
body { font-family: Arial, sans-serif; margin: 0; padding: 0; }
.app-container { padding: 20px; }
header { margin-bottom: 16px }
</style>

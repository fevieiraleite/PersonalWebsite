<script setup lang="ts">
import { ref } from 'vue'
import Button from 'primevue/button'
import Drawer from 'primevue/drawer'

const navMenuVisible = ref(false)
</script>

<template>
  <div class="card flex justify-left p-2">
    <Drawer v-model:visible="navMenuVisible" header="Drawer">
      <p>
        Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut
        labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco
        laboris nisi ut aliquip ex ea commodo consequat.
      </p>
    </Drawer>
    <Button icon="pi pi-bars" @click="navMenuVisible = true" />
  </div>
</template>
<style scoped></style>

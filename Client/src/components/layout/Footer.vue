<script setup lang="ts">
import Button from 'primevue/button'

function sendEmail() {
  alert('TODO')
}
</script>
<template>
  <footer class="w-full py-8 px-4 mt-20 border-t border-surface-200 dark:border-surface-800">
    <div class="max-w-6xl mx-auto flex flex-col md:flex-row justify-between items-center gap-6">
      <div class="text-surface-600 dark:text-surface-400 text-sm">
        <p>© 2026 Fernando Leite. Built with Vue 3 & .NET 10.</p>
      </div>

      <div class="flex gap-2">
        <Button
          icon="pi pi-github"
          variant="text"
          rounded
          aria-label="GitHub"
          as="a"
          href="https://github.com/fevieiraleite"
          target="_blank"
        />
        <Button
          icon="pi pi-linkedin"
          variant="text"
          rounded
          aria-label="LinkedIn"
          as="a"
          href="https://linkedin.com/in/fernandovleite"
          target="_blank"
        />
        <Button
          icon="pi pi-envelope"
          variant="text"
          rounded
          aria-label="Email"
          @click="sendEmail"
        />
      </div>
    </div>
  </footer>
</template>

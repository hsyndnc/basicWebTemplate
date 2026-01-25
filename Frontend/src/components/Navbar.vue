<script setup>
import { ref, onMounted, onUnmounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'

const router = useRouter()
const route = useRoute()
const isScrolled = ref(false)
const mobileMenuOpen = ref(false)

const handleScroll = () => {
  isScrolled.value = window.scrollY > 20
}

const toggleMenu = () => {
  mobileMenuOpen.value = !mobileMenuOpen.value
}

const scrollToContact = async () => {
  mobileMenuOpen.value = false
  
  // If we are not on home, go to home
  if (route.path !== '/') {
    await router.push('/')
    // Short wait for DOM to mount Contact section
    setTimeout(() => {
      const contactSection = document.getElementById('contact')
      if (contactSection) {
        contactSection.scrollIntoView({ behavior: 'smooth' })
      }
    }, 300)
  } else {
    // Already on home matches, direct scroll
    const contactSection = document.getElementById('contact')
    if (contactSection) {
      contactSection.scrollIntoView({ behavior: 'smooth' })
    }
  }
}

onMounted(() => {
  window.addEventListener('scroll', handleScroll)
  handleScroll()
})

onUnmounted(() => {
  window.removeEventListener('scroll', handleScroll)
})
</script>

<template>
  <header :class="{ 'scrolled': isScrolled }">
    <div class="container navbar-content">
      <div class="logo">
        <router-link to="/">
          <span class="logo-icon">Target</span>Web
        </router-link>
      </div>

      <!-- Desktop Nav -->
      <nav class="desktop-nav">
        <router-link to="/">Home</router-link>
        <router-link to="/listings">Listings</router-link>
        <router-link to="/about">About</router-link>
        <a href="#" @click.prevent="scrollToContact">Contact</a>
        <button class="btn btn-primary btn-sm">Add Listing</button>
      </nav>

      <!-- Mobile Toggle -->
      <button class="menu-toggle" @click="toggleMenu" aria-label="Toggle menu">
        <span class="hamburger"></span>
      </button>

      <!-- Mobile Nav -->
      <nav class="mobile-nav" :class="{ 'open': mobileMenuOpen }">
        <router-link to="/" @click="mobileMenuOpen = false">Home</router-link>
        <router-link to="/listings" @click="mobileMenuOpen = false">Listings</router-link>
        <router-link to="/about" @click="mobileMenuOpen = false">About</router-link>
        <a href="#" @click.prevent="scrollToContact">Contact</a>
      </nav>
    </div>
  </header>
</template>

<style scoped>
header {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: var(--header-height);
  z-index: 1000;
  transition: all 0.3s ease;
  background-color: var(--glass-bg); /* Always Grey */
  backdrop-filter: var(--glass-blur) saturate(180%);
  -webkit-backdrop-filter: var(--glass-blur) saturate(180%);
  border-bottom: var(--glass-border);
}

header.scrolled {
  box-shadow: var(--shadow-sm); /* Only add shadow on scroll */
}

.navbar-content {
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 100%;
}

.logo a {
  font-size: 1.5rem;
  font-weight: 700;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.logo-icon {
  color: var(--primary-color);
}

.desktop-nav {
  display: flex;
  align-items: center;
  gap: 2rem;
}

.desktop-nav a {
  font-weight: 500;
  font-size: var(--text-sm);
}

.desktop-nav a:hover {
  color: var(--primary-color);
}

.btn-sm {
  padding: 0.5rem 1.25rem;
  font-size: var(--text-sm);
}

/* Mobile Menu */
.menu-toggle {
  display: none;
  font-size: 1.5rem;
}

.mobile-nav {
  position: absolute;
  top: var(--header-height);
  left: 0;
  width: 100%;
  background-color: var(--surface-color);
  padding: 1rem;
  display: flex;
  flex-direction: column;
  gap: 1rem;
  border-bottom: 1px solid var(--border-color);
  transform: translateY(-150%);
  transition: transform 0.3s ease;
  z-index: 999;
}

.mobile-nav.open {
  transform: translateY(0);
  box-shadow: var(--shadow-lg);
}

@media (max-width: 768px) {
  .desktop-nav {
    display: none;
  }
  .menu-toggle {
    display: block;
  }
}
</style>

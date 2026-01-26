<script setup>
import { useRouter, useRoute } from 'vue-router'

const currentYear = new Date().getFullYear()
const router = useRouter()
const route = useRoute()

const scrollToContact = async () => {
  if (route.path !== '/') {
    await router.push('/')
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
</script>

<template>
  <footer>
    <div class="container footer-content">
      <div class="footer-col">
        <h3>TargetWeb</h3>
        <p>Gayrimenkul sektöründe güvenilir çözüm ortağınız. Modern ve kullanıcı dostu arayüzlerimizle hizmetinizdeyiz.</p>
      </div>
      
      <div class="footer-col">
        <h4>Bağlantılar</h4>
        <ul>
          <li><router-link to="/">Anasayfa</router-link></li>
          <li><router-link to="/listings">İlanlar</router-link></li>
          <li><router-link to="/about">Hakkımızda</router-link></li>
          <li><a href="#" @click.prevent="scrollToContact">İletişim</a></li>
        </ul>
      </div>

      <div class="footer-col">
        <h4>Yasal</h4>
        <ul>
          <li><a href="#">Gizlilik Politikası</a></li>
          <li><a href="#">Kullanım Şartları</a></li>
        </ul>
      </div>

      <div class="footer-col">
        <h4>Sosyal Medya</h4>
        <div class="social-links">
          <a href="#" aria-label="Twitter">TW</a>
          <a href="#" aria-label="GitHub">GH</a>
          <a href="#" aria-label="LinkedIn">IN</a>
        </div>
      </div>
    </div>
    <div class="sub-footer">
      <div class="container">
        <p>&copy; {{ currentYear }} TargetWeb Template. All rights reserved.</p>
      </div>
    </div>
  </footer>
</template>

<style scoped>
footer {
  background-color: #1f2937; /* Dark Grey */
  color: white;
  border-top: 1px solid #374151;
  padding-top: 4rem;
  margin-top: auto;
}

.footer-content {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 3rem;
  padding-bottom: 4rem;
}

.footer-col h3 {
  font-size: 1.5rem;
  margin-bottom: 1rem;
  color: white;
}

.footer-col h4 {
  font-size: 1rem;
  font-weight: 600;
  margin-bottom: 1rem;
  color: #f3f4f6; /* Light Grey Text */
}

.footer-col p {
  color: #9ca3af; /* Muted Light Grey */
  font-size: 0.9rem;
  line-height: 1.6;
}

.footer-col ul li {
  margin-bottom: 0.5rem;
}

.footer-col ul li a {
  color: #d1d5db;
  font-size: 0.9rem;
}

.footer-col ul li a:hover {
  color: var(--primary-color);
}

.social-links {
  display: flex;
  gap: 1rem;
}

.social-links a {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background-color: rgba(255,255,255,0.1);
  border: 1px solid rgba(255,255,255,0.2);
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 700;
  font-size: 0.8rem;
  transition: all 0.2s;
  color: white;
}

.social-links a:hover {
  background-color: var(--primary-color);
  color: white;
  border-color: var(--primary-color);
}

.sub-footer {
  border-top: 1px solid #374151;
  padding: 1.5rem 0;
  text-align: center;
}

.sub-footer p {
  font-size: 0.8rem;
  color: #9ca3af;
}
</style>

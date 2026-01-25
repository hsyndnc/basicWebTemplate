<script setup>
import { ref } from 'vue'

const form = ref({
  name: '',
  email: '',
  message: ''
})

const submitForm = () => {
  // In a real app, this would send data to backend
  alert(`Teşekkürler ${form.value.name}! Mesajınız alındı.Size en kısa sürede döneceğiz.`)
  form.value = { name: '', email: '', message: '' }
}
</script>

<template>
  <section class="contact-section">
    <div class="container">
      <div class="section-header">
        <h2>İletişime Geçin</h2>
        <p>Sorularınız mı var? Ekibimiz size yardımcı olmaya hazır.</p>
      </div>

      <div class="contact-card">
        <div class="contact-grid">
          <!-- Left: Info -->
          <div class="contact-info">
            <h3>Bize Ulaşın</h3>
            <p class="intro">
              Hayalinizdeki evi bulmak veya gayrimenkulünüzü değerinde satmak için bizi arayın.
            </p>

            <div class="info-item">
              <div class="icon">📍</div>
              <div>
                <strong>Adres</strong>
                <p>Cumhuriyet Cad. No:123, Şişli / İstanbul</p>
              </div>
            </div>

            <div class="info-item">
              <div class="icon">📞</div>
              <div>
                <strong>Telefon</strong>
                <p>+90 (212) 555 0123</p>
              </div>
            </div>

            <div class="info-item">
              <div class="icon">✉️</div>
              <div>
                <strong>Email</strong>
                <p>info@targetweb.com</p>
              </div>
            </div>

            <div class="social-row">
               <!-- Social icons placeholder -->
            </div>
          </div>

          <!-- Right: Form -->
          <div class="contact-form-wrapper">
            <form @submit.prevent="submitForm" class="contact-form">
              <div class="form-group">
                <label for="name">Adınız Soyadınız</label>
                <input type="text" id="name" v-model="form.name" required placeholder="Jhon Doe" />
              </div>

              <div class="form-group">
                <label for="email">E-posta Adresiniz</label>
                <input type="email" id="email" v-model="form.email" required placeholder="jhon@example.com" />
              </div>

              <div class="form-group">
                <label for="message">Mesajınız</label>
                <textarea id="message" v-model="form.message" rows="4" required placeholder="Size nasıl yardımcı olabiliriz?"></textarea>
              </div>

              <button type="submit" class="btn btn-primary w-full">Mesaj Gönder</button>
            </form>
          </div>
        </div>
      </div>
    </div>
  </section>
</template>

<style scoped>
.contact-section {
  padding: 6rem 0;
  background-color: var(--bg-color);
  scroll-margin-top: 100px; /* Ensures scroll stops below the navbar */
}

.section-header {
  text-align: center;
  margin-bottom: 3rem;
}

.section-header h2 {
  font-size: 2.5rem;
  margin-bottom: 0.5rem;
}

.section-header p {
  color: var(--secondary-color);
  max-width: 600px;
  margin: 0 auto;
}

.contact-card {
  background-color: white; /* White Card */
  border-radius: 24px;
  box-shadow: var(--shadow-xl);
  overflow: hidden;
  border: 1px solid var(--border-color);
}

.contact-grid {
  display: grid;
  grid-template-columns: 1fr 1.5fr;
}

/* Left Side */
.contact-info {
  background-color: var(--primary-color);
  color: white;
  padding: 3rem;
  display: flex;
  flex-direction: column;
  gap: 2rem;
}

.contact-info h3 {
  font-size: 1.8rem;
  margin-bottom: 0.5rem;
  color: white;
}

.intro {
  color: rgba(255, 255, 255, 0.9);
  line-height: 1.6;
}

.info-item {
  display: flex;
  gap: 1rem;
  align-items: flex-start;
}

.icon {
  font-size: 1.5rem;
  background-color: rgba(255, 255, 255, 0.2);
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 50%;
}

.info-item strong {
  display: block;
  font-size: 0.9rem;
  margin-bottom: 0.2rem;
  opacity: 0.9;
}

.info-item p {
  font-size: 1rem;
  font-weight: 600;
}

/* Right Side */
.contact-form-wrapper {
  padding: 3rem;
}

.form-group {
  margin-bottom: 1.5rem;
}

.form-group label {
  display: block;
  margin-bottom: 0.5rem;
  font-weight: 500;
  font-size: 0.9rem;
  color: var(--text-color);
}

.form-group input,
.form-group textarea {
  width: 100%;
  padding: 0.8rem;
  border: 1px solid var(--border-color);
  border-radius: var(--radius-md);
  font-family: inherit;
  font-size: 1rem;
  transition: border-color 0.2s;
  background-color: #f9fafb;
}

.form-group input:focus,
.form-group textarea:focus {
  outline: none;
  border-color: var(--primary-color);
  background-color: white;
  box-shadow: 0 0 0 3px rgba(79, 70, 229, 0.1);
}

.w-full {
  width: 100%;
}

@media (max-width: 768px) {
  .contact-grid {
    grid-template-columns: 1fr;
  }
  
  .contact-info {
    padding: 2rem;
  }
  
  .contact-form-wrapper {
    padding: 2rem;
  }
}
</style>

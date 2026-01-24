<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'
import ListingCard from '../components/ListingCard.vue'
import ContactSection from '../components/ContactSection.vue'

const featuredListings = ref([])
const loading = ref(true)

onMounted(async () => {
  try {
    const response = await axios.get('http://localhost:5031/api/listing')
    // Show top 6 listings regardless of featured status (for demo purposes)
    featuredListings.value = response.data.slice(0, 6)
  } catch (error) {
    console.error('Error fetching listings:', error)
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div class="home-container">
    <!-- Real Estate Hero Section -->
    <section class="hero">
      <div class="container">
        <div class="hero-card">
          <div class="hero-content">
            <div class="hero-text">
              <span class="badge badge-light">Hakkımızda</span>
              <h1 class="text-white">Hayalinizdeki Yaşamı <span class="text-accent">İnşa Ediyoruz.</span></h1>
              <p class="text-light-gray">
                TargetWeb Emlak olarak, yılların getirdiği deneyim ve geniş portföyümüzle size en uygun gayrimenkulü buluyoruz. 
                Müşteri memnuniyetini ön planda tutan profesyonel ekibimizle, güvenilir ve şeffaf bir süreç sunuyoruz.
              </p>
              
              <div class="stats-row border-light">
                <div class="stat">
                  <span class="stat-num text-white">200+</span>
                  <span class="stat-label text-light-gray">İlan</span>
                </div>
                <div class="stat">
                  <span class="stat-num text-white">50+</span>
                  <span class="stat-label text-light-gray">Danışman</span>
                </div>
                <div class="stat">
                  <span class="stat-num text-white">10k+</span>
                  <span class="stat-label text-light-gray">Mutlu Müşteri</span>
                </div>
              </div>
            </div>
            <div class="hero-visual">
               <img src="https://images.unsplash.com/photo-1497366216548-37526070297c?q=80&w=2301&auto=format&fit=crop" alt="Office" class="hero-image" />
               <div class="experience-badge bg-white text-dark">
                  <span class="exp-number">10+</span>
                  <span class="exp-text">Yıllık<br>Tecrübe</span>
               </div>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- Featured Listings Section -->
    <section class="featured-listings">
      <div class="container">
        <div class="section-header">
          <h2>Öne Çıkan İlanlar</h2>
          <p>Uzmanlarımız tarafından sizin için seçildi.</p>
        </div>
        
        <div v-if="loading" class="loading">Loading properties...</div>
        
        <div v-else class="features-grid">
          <ListingCard 
            v-for="listing in featuredListings" 
            :key="listing.id" 
            :listing="listing" 
          />
        </div>
        
        <div class="view-all-container">
           <router-link to="/listings" class="btn btn-outline">Tüm İlanları Gör</router-link>
        </div>
      </div>
    </section>



    <!-- Contact Section Component -->
    <ContactSection id="contact" />
  </div>
</template>

<style scoped>
/* Hero Section */
.hero {
  position: relative;
  padding: 4rem 0 4rem;
  background-color: #f8fafc;
}

.hero-card {
  background-color: #e2e8f0; /* Light Grey Card */
  border-radius: 24px;
  padding: 4rem;
  box-shadow: var(--shadow-xl);
  color: var(--text-color); /* Default text dark */
  overflow: hidden;
  position: relative;
}

/* Optional: Add a subtle gradient or pattern overlay if desired */
.hero-card::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: linear-gradient(135deg, rgba(255,255,255,0.5) 0%, rgba(255,255,255,0) 100%);
  pointer-events: none;
}

.hero-content {
  display: grid;
  grid-template-columns: 1fr 1fr;
  align-items: center;
  gap: 4rem;
  position: relative;
  z-index: 1;
}

.hero-image {
  width: 100%;
  border-radius: var(--radius-lg);
  box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1);
  transform: rotate(2deg);
  transition: transform 0.3s;
}

.hero-image:hover {
  transform: rotate(0deg);
}

.hero-visual {
  position: relative;
}

/* Badge on Image (Primary blue on light) */
.experience-badge.bg-white {
  background-color: var(--primary-color);
  color: white;
}

.experience-badge {
  position: absolute;
  bottom: -30px;
  right: -30px;
  padding: 2rem;
  border-radius: var(--radius-lg);
  box-shadow: var(--shadow-lg);
  text-align: center;
}

.hero-stats-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 1.5rem;
  margin-top: 2.5rem;
  padding-top: 2rem;
  border-top: 1px solid rgba(0,0,0,0.05);
}

.hero-stat-item {
  display: flex;
  align-items: center;
  gap: 0.8rem;
  background-color: rgba(255,255,255,0.6); /* Semi-transparent white */
  padding: 1rem;
  border-radius: var(--radius-md);
  box-shadow: var(--shadow-sm);
  transition: transform 0.2s;
}

.hero-stat-item:hover {
  transform: translateY(-3px);
  background-color: white;
  box-shadow: var(--shadow-md);
}

.stat-icon-sm {
  font-size: 1.5rem;
  background-color: var(--primary-color);
  color: white;
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 50%;
}

.stat-num {
  font-size: 1.25rem;
  font-weight: 800;
  color: var(--text-color);
  line-height: 1.1;
  display: block;
}

.stat-label {
  font-size: 0.85rem;
  color: var(--secondary-color);
  font-weight: 600;
}

/* Text Colors - Dark for Light Card */
.text-white { color: #1e293b !important; } /* Re-mapped to dark */
.text-light-gray { color: #475569 !important; } /* Darker grey */
.text-accent { color: var(--primary-color) !important; }
.text-dark { color: #1e293b !important; }

/* Badge (Darker background for light card) */
.badge-light {
  background-color: rgba(14, 165, 233, 0.1);
  color: var(--primary-color);
}



/* Featured Listings */
.featured-listings {
  padding: 4rem 0;
  background-color: #f8fafc;
  border-top: 1px solid var(--border-color);
}

.section-header {
  text-align: center;
  margin-bottom: 3rem;
}

.section-header h2 {
  font-size: 2.5rem;
  margin-bottom: 0.5rem;
}

.features-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr); /* Force 3 columns as requested */
  gap: 2rem;
  margin-bottom: 3rem;
}

@media (max-width: 1024px) {
  .features-grid {
    grid-template-columns: repeat(2, 1fr);
  }
}

@media (max-width: 640px) {
  .features-grid {
    grid-template-columns: 1fr;
  }
}

.view-all-container {
  text-align: center;
}

/* Responsive */
@media (max-width: 768px) {
  .hero-content {
    grid-template-columns: 1fr;
    text-align: center;
  }
  
  .hero-image {
    max-height: 300px;
    object-fit: cover;
  }
  
  h1 {
    font-size: 2.5rem;
  }
  
  .stats-row {
    justify-content: center;
  }
  
  .search-box {
    width: 100%;
  }
}

/* About Section Styles */
.about-section {
  padding: 6rem 0;
  background-color: #ffffff; /* White background to contrast with grey pages */
}

.about-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  align-items: center;
  gap: 4rem;
}

.about-content h2 {
  font-size: 2.5rem;
  margin-bottom: 1.5rem;
  line-height: 1.2;
}

.about-content p {
  font-size: 1.1rem;
  color: var(--secondary-color);
  margin-bottom: 2rem;
  line-height: 1.6;
}

.about-features {
  list-style: none;
  margin-bottom: 2rem;
}

.about-features li {
  margin-bottom: 0.75rem;
  font-weight: 500;
  font-size: 1.05rem;
}

.about-image-frame {
  position: relative;
  border-radius: 24px;
  overflow: hidden;
  box-shadow: var(--shadow-lg);
  height: 500px;
}

.about-img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

@media (max-width: 900px) {
  .about-grid {
    grid-template-columns: 1fr;
    text-align: center;
  }
  
  .about-content p {
    margin-left: auto;
    margin-right: auto;
  }
  
  .about-features {
    display: inline-block;
    text-align: left;
  }
}
</style>

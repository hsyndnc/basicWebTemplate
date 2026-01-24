<template>
  <div class="about-page">
    <div class="container">
       <div class="about-grid">
         <div class="about-content">
            <span class="badge badge-light" style="background:#e0e7ff; color: #4338ca;">Biz Kimiz?</span>
            <h1>Gayrimenkulde Güvenin Adresi</h1>
            <p>
              2010 yılından beri sektörde öncü olan TargetWeb, binlerce aileyi hayalindeki evle buluşturdu.
              Şeffaflık, güven ve profesyonellik ilkelerimizden ödün vermeden çalışıyoruz.
            </p>
            <p>
              Uzman ekibimiz, piyasa analizlerinden hukuki süreçlere kadar her adımda yanınızdadır. 
              Sadece ev satmıyor, yeni bir yaşama başlarken size rehberlik ediyoruz.
            </p>
            <div class="stats-grid">
              <div class="stat-card">
                <div class="stat-icon">🏆</div>
                <div class="stat-info">
                  <span class="stat-value">13+</span>
                  <span class="stat-label">Yıllık Tecrübe</span>
                </div>
              </div>
              <div class="stat-card">
                <div class="stat-icon">🏠</div>
                <div class="stat-info">
                  <span class="stat-value">5000+</span>
                  <span class="stat-label">Ev Sahibi</span>
                </div>
              </div>
              <div class="stat-card">
                <div class="stat-icon">⭐</div>
                <div class="stat-info">
                  <span class="stat-value">%100</span>
                  <span class="stat-label">Memnuniyet</span>
                </div>
              </div>
              <div class="stat-card">
                <div class="stat-icon">👥</div>
                <div class="stat-info">
                  <span class="stat-value">50+</span>
                  <span class="stat-label">Uzman Danışman</span>
                </div>
              </div>
            </div>
         </div>
         <div class="about-image-frame">
            <img src="https://images.unsplash.com/photo-1560518883-ce09059eeffa?q=80&w=2273&auto=format&fit=crop" alt="About Us" class="about-img" />
         </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.about-page {
  padding: 8rem 0; /* Top padding for fixed nav */
  background-color: var(--bg-color);
  min-height: 80vh;
}

.about-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  align-items: center;
  gap: 4rem;
}

.about-content h1 {
  font-size: 3rem;
  margin-bottom: 1.5rem;
  line-height: 1.2;
}

.about-content p {
  font-size: 1.1rem;
  color: var(--secondary-color);
  margin-bottom: 2rem;
  line-height: 1.6;
}

/* Modern Stats Grid */
.stats-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1.5rem;
  margin-top: 2rem;
}

.stat-card {
  background-color: white;
  padding: 1.5rem;
  border-radius: var(--radius-md);
  box-shadow: var(--shadow-sm);
  display: flex;
  align-items: center;
  gap: 1rem;
  border: 1px solid var(--border-color);
  transition: transform 0.2s;
}

.stat-card:hover {
  transform: translateY(-3px);
  box-shadow: var(--shadow-md);
  border-color: var(--primary-color);
}

.stat-icon {
  font-size: 2rem;
  background-color: var(--surface-color);
  width: 50px;
  height: 50px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 50%;
}

.stat-info {
  display: flex;
  flex-direction: column;
}

.stat-value {
  font-size: 1.5rem;
  font-weight: 800;
  color: var(--primary-color);
  line-height: 1.1;
}

.stat-label {
  font-size: 0.85rem;
  color: var(--secondary-color);
  font-weight: 500;
}

.about-image-frame {
  position: relative;
  border-radius: 24px;
  overflow: hidden;
  box-shadow: var(--shadow-lg);
  height: 600px;
}

.about-img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

@media (max-width: 900px) {
  .about-grid {
    grid-template-columns: 1fr;
  }
  .about-image-frame {
    height: 400px;
  }
}
</style>

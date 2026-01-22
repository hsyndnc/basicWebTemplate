<script setup>
const currentYear = new Date().getFullYear()
</script>

<template>
  <footer>
    <div class="container footer-content">
      <div class="footer-col">
        <h3>TargetWeb</h3>
        <p>A premium, universal web template built with .NET and Vue.js.</p>
      </div>
      
      <div class="footer-col">
        <h4>Links</h4>
        <ul>
          <li><a href="#">Home</a></li>
          <li><a href="#">About</a></li>
          <li><a href="#">Services</a></li>
          <li><a href="#">Contact</a></li>
        </ul>
      </div>

      <div class="footer-col">
        <h4>Legal</h4>
        <ul>
          <li><a href="#">Privacy Policy</a></li>
          <li><a href="#">Terms of Service</a></li>
        </ul>
      </div>

      <div class="footer-col">
        <h4>Connect</h4>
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

import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [RouterLink],
  template: `
    <footer style="background: var(--primary); color: white; padding: 3rem 0 1.5rem; margin-top: auto;">
      <div class="container">
        <div class="row g-4">
          <div class="col-lg-4">
            <div class="d-flex align-items-center gap-2 mb-3">
              <i class="bi bi-soundwave fs-4" style="color: var(--accent-light);"></i>
              <span style="font-weight: 800; font-size: 1.25rem;">SoundStore</span>
            </div>
            <p style="color: rgba(255,255,255,0.6); font-size: 0.9rem; max-width: 300px;">
              Premium audio equipment for every lifestyle. Discover the perfect sound experience.
            </p>
            <div class="d-flex gap-3 mt-3">
              <a href="#" class="text-white opacity-50" style="font-size: 1.25rem;"><i class="bi bi-facebook"></i></a>
              <a href="#" class="text-white opacity-50" style="font-size: 1.25rem;"><i class="bi bi-instagram"></i></a>
              <a href="#" class="text-white opacity-50" style="font-size: 1.25rem;"><i class="bi bi-twitter-x"></i></a>
              <a href="#" class="text-white opacity-50" style="font-size: 1.25rem;"><i class="bi bi-youtube"></i></a>
            </div>
          </div>
          <div class="col-6 col-lg-2">
            <h6 class="fw-bold mb-3">Shop</h6>
            <ul class="list-unstyled" style="color: rgba(255,255,255,0.6); font-size: 0.9rem; line-height: 2;">
              <li><a routerLink="/products" class="text-white-50 text-decoration-none">All Products</a></li>
              <li><a routerLink="/products?categoryId=1" class="text-white-50 text-decoration-none">Headphones</a></li>
              <li><a routerLink="/products?categoryId=3" class="text-white-50 text-decoration-none">Earbuds</a></li>
              <li><a routerLink="/products?categoryId=4" class="text-white-50 text-decoration-none">Speakers</a></li>
            </ul>
          </div>
          <div class="col-6 col-lg-2">
            <h6 class="fw-bold mb-3">Support</h6>
            <ul class="list-unstyled" style="color: rgba(255,255,255,0.6); font-size: 0.9rem; line-height: 2;">
              <li><a href="#" class="text-white-50 text-decoration-none">Help Center</a></li>
              <li><a href="#" class="text-white-50 text-decoration-none">Returns</a></li>
              <li><a href="#" class="text-white-50 text-decoration-none">Shipping</a></li>
              <li><a href="#" class="text-white-50 text-decoration-none">Contact Us</a></li>
            </ul>
          </div>
          <div class="col-lg-4">
            <h6 class="fw-bold mb-3">Newsletter</h6>
            <p style="color: rgba(255,255,255,0.6); font-size: 0.9rem;">Subscribe for exclusive deals and new arrivals.</p>
            <div class="input-group mt-2">
              <input type="email" class="form-control" placeholder="Your email" style="background: rgba(255,255,255,0.1); border: 1px solid rgba(255,255,255,0.2); color: white;">
              <button class="btn px-3" style="background: var(--accent); color: white; border: none;">Subscribe</button>
            </div>
          </div>
        </div>
        <hr style="border-color: rgba(255,255,255,0.1); margin: 2rem 0 1rem;">
        <div class="text-center" style="color: rgba(255,255,255,0.4); font-size: 0.85rem;">
          &copy; 2026 SoundStore. All rights reserved.
        </div>
      </div>
    </footer>
  `
})
export class FooterComponent {}

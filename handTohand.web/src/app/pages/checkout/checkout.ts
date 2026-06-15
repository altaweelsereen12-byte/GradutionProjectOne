import { HttpClient, HttpClientModule, HttpHeaders } from '@angular/common/http';
import { Component, inject, OnInit, OnDestroy, NgZone } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { LogedinService } from '../../services/logedin.service';
import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import * as L from 'leaflet';

// Fix Leaflet default marker icon paths (broken by webpack)
delete (L.Icon.Default.prototype as any)._getIconUrl;
L.Icon.Default.mergeOptions({
  iconRetinaUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon-2x.png',
  iconUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon.png',
  shadowUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-shadow.png',
});

@Component({
  selector: 'app-checkout',
  imports: [RouterModule, FormsModule, NzSpinModule, HttpClientModule, CommonModule, NgxSliderModule],
  templateUrl: './checkout.html',
  styleUrl: './checkout.scss',
  standalone: true
})
export class Checkout implements OnInit, OnDestroy {
  private http = inject(HttpClient);
  toastr = inject(ToastrService);
  route = inject(ActivatedRoute);
  loggedInService = inject(LogedinService);
  router = inject(Router);
  private ngZone = inject(NgZone);

  user: any;
  cartItems: any[] = [];
  isLoadingSearch = false;
  subtotal: number = 0;
  mapSearchQuery = '';
  isSearchingAddress = false;

  // Leaflet instances
  private map!: L.Map;
  private marker!: L.Marker;

  checkoutModel = {
    country: 'Jordan',
    firstName: '',
    lastName: '',
    address: '',
    state: '',
    postal: '',
    email: '',
    phone: '',
    orderNotes: '',
    deliveryInstructions: '',
    latitude: null as number | null,
    longitude: null as number | null,
    locationAddress: ''
  };

  // ── Lifecycle ────────────────────────────────────────────────────────
  ngOnInit(): void {
    if (!this.loggedInService.isLoggedIn()) {
      this.toastr.error('You Must Login Before Placing an Order');
      this.router.navigate(['/login']);
      return;
    }
    this.getCart();
    this.getUser();
    // Wait for DOM to be fully painted before initialising Leaflet
    setTimeout(() => this.initMap(), 500);
  }

  ngOnDestroy(): void {
    if (this.map) {
      this.map.remove();
    }
  }

  // ── Leaflet / OpenStreetMap ──────────────────────────────────────────
  private initMap(): void {
    // Default centre: Amman, Jordan
    const defaultLat = 31.9539;
    const defaultLng = 35.9106;

    this.map = L.map('delivery-map', {
      center: [defaultLat, defaultLng],
      zoom: 13,
      zoomControl: true,
    });

    // OpenStreetMap tile layer — 100% free, no API key
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: '© <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
    }).addTo(this.map);

    // Draggable marker at default position
    this.marker = L.marker([defaultLat, defaultLng], { draggable: true })
      .addTo(this.map)
      .bindPopup('Drag me or click the map to set your delivery location')
      .openPopup();

    // Click on map → move marker
    this.map.on('click', (e: L.LeafletMouseEvent) => {
      this.ngZone.run(() => {
        this.placeMarker(e.latlng.lat, e.latlng.lng);
      });
    });

    // Drag marker → reverse geocode
    this.marker.on('dragend', () => {
      this.ngZone.run(() => {
        const pos = this.marker.getLatLng();
        this.reverseGeocode(pos.lat, pos.lng);
      });
    });

    // ✅ Fix split/broken tiles: recalculate container size after render
    setTimeout(() => {
      this.map.invalidateSize({ animate: false });
    }, 200);
  }

  /** Move marker to lat/lng and reverse geocode */
  private placeMarker(lat: number, lng: number): void {
    this.marker.setLatLng([lat, lng]);
    this.map.panTo([lat, lng]);
    this.reverseGeocode(lat, lng);
  }

  /**
   * Reverse geocode using Nominatim (free OSM geocoding service).
   * Terms of use: https://operations.osmfoundation.org/policies/nominatim/
   */
  private reverseGeocode(lat: number, lng: number): void {
    this.checkoutModel.latitude = lat;
    this.checkoutModel.longitude = lng;

    const url = `https://nominatim.openstreetmap.org/reverse?lat=${lat}&lon=${lng}&format=json`;

    this.http.get<any>(url, {
      headers: { 'Accept-Language': 'en' }
    }).subscribe({
      next: (res) => {
        this.ngZone.run(() => {
          const address = res?.display_name ?? `${lat.toFixed(5)}, ${lng.toFixed(5)}`;
          this.checkoutModel.locationAddress = address;
          this.marker.setPopupContent(`📍 ${address}`).openPopup();
          // Auto-fill address field if still empty
          if (!this.checkoutModel.address) {
            this.checkoutModel.address = address;
          }
        });
      },
      error: () => {
        this.checkoutModel.locationAddress = `${lat.toFixed(5)}, ${lng.toFixed(5)}`;
      }
    });
  }

  /** Use browser geolocation */
  useMyLocation(): void {
    if (!navigator.geolocation) {
      this.toastr.warning('Geolocation is not supported by your browser.');
      return;
    }
    navigator.geolocation.getCurrentPosition(
      (position) => {
        const lat = position.coords.latitude;
        const lng = position.coords.longitude;
        this.ngZone.run(() => {
          this.map.setView([lat, lng], 16);
          this.placeMarker(lat, lng);
        });
      },
      () => {
        this.toastr.error('Unable to retrieve your location. Please allow location access.');
      }
    );
  }

  /** Forward geocode a typed address using Nominatim */
  searchOnMap(): void {
    if (!this.mapSearchQuery.trim()) return;
    this.isSearchingAddress = true;

    const url = `https://nominatim.openstreetmap.org/search?q=${encodeURIComponent(this.mapSearchQuery)}&format=json&limit=1&countrycodes=jo`;

    this.http.get<any[]>(url, {
      headers: { 'Accept-Language': 'en' }
    }).subscribe({
      next: (results) => {
        this.ngZone.run(() => {
          this.isSearchingAddress = false;
          if (results && results.length > 0) {
            const lat = parseFloat(results[0].lat);
            const lng = parseFloat(results[0].lon);
            this.map.setView([lat, lng], 16);
            this.placeMarker(lat, lng);
          } else {
            this.toastr.error('Address not found. Try a different search term.');
          }
        });
      },
      error: () => {
        this.ngZone.run(() => {
          this.isSearchingAddress = false;
          this.toastr.error('Search failed. Please try again.');
        });
      }
    });
  }

  // ── Order ────────────────────────────────────────────────────────────
  placeOrder(): void {
    if (
      !this.checkoutModel.firstName ||
      !this.checkoutModel.lastName ||
      !this.checkoutModel.address ||
      !this.checkoutModel.email ||
      !this.checkoutModel.phone ||
      !this.checkoutModel.postal ||
      !this.checkoutModel.state
    ) {
      this.toastr.error('Please fill in all required fields.');
      return;
    }

    if (!this.checkoutModel.latitude || !this.checkoutModel.longitude) {
      this.toastr.error('Please select your delivery location on the map.');
      return;
    }

    const orderData = {
      userId: this.user.id,
      shoppingAddress: this.checkoutModel.address,
      state: this.checkoutModel.state,
      postal: this.checkoutModel.postal,
      orderNote: this.checkoutModel.orderNotes,
      deliveryInstructions: this.checkoutModel.deliveryInstructions,
      latitude: this.checkoutModel.latitude,
      longitude: this.checkoutModel.longitude,
      locationAddress: this.checkoutModel.locationAddress,
      items: this.cartItems
    };

    const token = this.loggedInService.getToken();
    const headers = new HttpHeaders({ Authorization: `Bearer ${token}` });
    this.isLoadingSearch = true;

    this.http.post(`https://meryamtest-001-site1.etempurl.com/api/orders/create`, orderData, { headers }).subscribe({
      next: (res: any) => {
        this.isLoadingSearch = false;
        if (res?.success) {
          this.toastr.success('Your order has been placed successfully!');
          this.router.navigate(['/profile']);
        } else {
          this.toastr.error(res?.message || 'Something went wrong.');
        }
      },
      error: () => {
        this.isLoadingSearch = false;
        this.toastr.error('Failed to create the order. Please try again later.');
      }
    });
  }

  // ── Data Fetching ────────────────────────────────────────────────────
  getUser(): void {
    const token = this.loggedInService.getToken();
    const headers = new HttpHeaders({ Authorization: `Bearer ${token}` });
    this.isLoadingSearch = true;

    this.http.get(`https://meryamtest-001-site1.etempurl.com/api/cart/userDetails`, { headers }).subscribe({
      next: (res: any) => {
        this.isLoadingSearch = false;
        this.user = res;
        this.checkoutModel.firstName = this.user.firstName;
        this.checkoutModel.lastName = this.user.lastName;
        this.checkoutModel.phone = this.user.mobileNumber;
        this.checkoutModel.email = this.user.email;
      },
      error: () => {
        this.isLoadingSearch = false;
        this.toastr.error('Failed to load user data. Try again later.');
      }
    });
  }

  getCart(): void {
    const token = this.loggedInService.getToken();
    const headers = new HttpHeaders({ Authorization: `Bearer ${token}` });
    this.isLoadingSearch = true;

    this.http.get(`https://meryamtest-001-site1.etempurl.com/api/cart/cartItem`, { headers }).subscribe({
      next: (res: any) => {
        this.isLoadingSearch = false;
        this.cartItems = res.items || [];
        console.log(this.cartItems)
        this.calculateSubtotal();
      },
      error: () => {
        this.isLoadingSearch = false;
        this.toastr.error('Failed to load cart. Try again later.');
      }
    });
  }

  calculateSubtotal(): void {
    this.subtotal = this.cartItems.reduce(
      (acc, item) => acc + item.quantity * item.unitPrice, 0
    );
  }
}

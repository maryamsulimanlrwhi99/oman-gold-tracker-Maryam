import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface GoldPrice {
  karatValue: number;
  karat: string;
  price: number;
}

@Injectable({
  providedIn: 'root'
})
export class GoldService {
  private apiUrl = 'http://localhost:5000/api/goldprices';

  constructor(private http: HttpClient) {}

  getPrices(): Observable<GoldPrice[]> {
    return this.http.get<GoldPrice[]>(this.apiUrl);
  }
}
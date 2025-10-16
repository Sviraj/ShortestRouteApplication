import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface RouteResponse {
  shortestPath: string[];
  totalDistance: number;
  message: string;
}

@Injectable({
  providedIn: 'root'
})
export class RouteService {
  private apiUrl = 'http://localhost:5105'; 

  constructor(private http: HttpClient) { }

  getNodes(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/api/Route/nodes`);
  }

  getShortestRoute(start: string, end: string): Observable<RouteResponse> {
    return this.http.get<RouteResponse>(`${this.apiUrl}/api/Route?start=${start}&end=${end}`);
  }
}
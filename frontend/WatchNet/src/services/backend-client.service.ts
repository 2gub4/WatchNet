import { Injectable } from "@angular/core";
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { Observable } from "rxjs";

@Injectable({ providedIn: 'root'})
export class BackendClientService {
    constructor(private httpClient: HttpClient) { }

    private readonly apiBaseUrl: string = 'http://localhost:5154'; //przenieść do pliku konfiguracyjnego

    testConnection(): Observable<any> {
      return this.httpClient.get<any>(`${this.apiBaseUrl}`);
    }
}
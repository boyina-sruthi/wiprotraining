import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, map, Observable, of } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class FileService {
  private apiUrl = 'http://localhost:3000/api';

  constructor(private http: HttpClient) { }

  writeFile(filename: string, content: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/write`, { filename, content });
  }

  readFile(filename: string): Observable<any> {
    return this.http.get(`${this.apiUrl}/read/${filename}`);
  }

  deleteFile(filename: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/delete/${filename}`);
  }

getFiles(): Observable<any> {
  return this.http.get(`${this.apiUrl}/files`).pipe(
    map(response => response), // Ensure proper response handling
    catchError(error => {
      console.error('Error fetching files:', error);
      return of ({ status: 'error', files: [] }); // Return empty array on error
    })
  );
}
}
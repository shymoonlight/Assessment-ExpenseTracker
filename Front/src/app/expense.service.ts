import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateExpenseRequest, Expense, ExpenseFilters, ExpenseSummary } from './expense.models';

@Injectable({ providedIn: 'root' })
export class ExpenseService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/expenses';
  getAll(filters: ExpenseFilters = {}): Observable<Expense[]> {
    let params = new HttpParams();
    if (filters.category) params = params.set('category', filters.category);
    if (filters.from) params = params.set('from', filters.from);
    if (filters.to) params = params.set('to', filters.to);
    return this.http.get<Expense[]>(this.url, { params });
  }
  create(request: CreateExpenseRequest): Observable<Expense> { return this.http.post<Expense>(this.url, request); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }
  getSummary(): Observable<ExpenseSummary> { return this.http.get<ExpenseSummary>(`${this.url}/summary`); }
}

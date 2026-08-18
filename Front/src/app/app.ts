import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { ApiValidationProblem, Expense, ExpenseFilters, ExpenseSummary } from './expense.models';
import { ExpenseService } from './expense.service';

type ExpenseControlName = 'amount' | 'category' | 'description' | 'date';

@Component({ selector: 'app-root', imports: [CommonModule, ReactiveFormsModule], templateUrl: './app.html', styleUrl: './app.css' })
export class App implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(ExpenseService);
  protected readonly expenses = signal<Expense[]>([]);
  protected readonly summary = signal<ExpenseSummary>({ total: 0, summaryPerCategory: {} });
  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly deletingId = signal<number | null>(null);
  protected readonly message = signal('');
  protected readonly error = signal('');
  protected readonly filterError = signal('');
  protected readonly today = this.dateInput(new Date());
  protected readonly categoryBreakdown = computed(() => Object.entries(this.summary().summaryPerCategory)
    .map(([category, amount]) => ({ category, amount })).sort((a, b) => b.amount - a.amount));

  protected readonly expenseForm = this.fb.group({
    amount: [null as number | null, [Validators.required, Validators.min(0.01)]],
    category: ['', [Validators.required, Validators.maxLength(60)]],
    description: ['', [Validators.required, Validators.maxLength(200)]],
    date: [this.today, Validators.required],
  });
  protected readonly filterForm = this.fb.nonNullable.group({ category: [''], from: [''], to: [''] });

  ngOnInit(): void { this.refresh(); }

  protected createExpense(): void {
    this.clearFeedback();
    const date = this.expenseForm.controls.date.value;
    if (this.expenseForm.invalid || !date || date > this.today) {
      this.expenseForm.markAllAsTouched();
      if (date && date > this.today) this.expenseForm.controls.date.setErrors({ futureDate: true });
      return;
    }
    const value = this.expenseForm.getRawValue();
    this.saving.set(true);
    this.api.create({
      amount: Number(value.amount), category: value.category!.trim(),
      description: value.description!.trim(), date: new Date(`${date}T12:00:00`).toISOString(),
    }).pipe(finalize(() => this.saving.set(false))).subscribe({
      next: () => {
        this.message.set('Expense added successfully.');
        this.expenseForm.reset({ amount: null, category: '', description: '', date: this.today });
        this.refresh(false);
      },
      error: (error: HttpErrorResponse) => this.handleCreateError(error),
    });
  }

  protected apiErrors(controlName: ExpenseControlName): string[] {
    return this.expenseForm.controls[controlName].errors?.['api'] ?? [];
  }

  protected applyFilters(): void {
    this.error.set('');
    this.filterError.set('');
    this.loadExpenses(this.filters());
  }
  protected clearFilters(): void {
    this.filterForm.reset({ category: '', from: '', to: '' });
    this.filterError.set('');
    this.loadExpenses();
  }
  protected deleteExpense(expense: Expense): void {
    if (!window.confirm(`Delete “${expense.description}”?`)) return;
    this.clearFeedback(); this.deletingId.set(expense.id);
    this.api.delete(expense.id).pipe(finalize(() => this.deletingId.set(null))).subscribe({
      next: () => { this.message.set('Expense deleted.'); this.refresh(false); },
      error: () => this.error.set('The expense could not be deleted.'),
    });
  }

  private refresh(showLoader = true): void {
    if (showLoader) this.loading.set(true);
    this.loadExpenses(this.filters(), false);
    this.api.getSummary().subscribe({
      next: summary => this.summary.set(summary),
      error: () => this.error.set('The summary could not be loaded.'),
    });
  }
  private loadExpenses(filters: ExpenseFilters = {}, manageLoader = true): void {
    if (manageLoader) {
      this.loading.set(true);
      this.filterError.set('');
    }
    this.api.getAll(filters).pipe(finalize(() => this.loading.set(false))).subscribe({
      next: expenses => this.expenses.set([...expenses].sort((a, b) => Date.parse(b.date) - Date.parse(a.date))),
      error: (error: HttpErrorResponse) => {
        const fallback = 'Expenses could not be loaded. Check that the API is running on port 7036.';
        const message = this.apiErrorMessage(error, fallback);

        if (this.validationProblem(error)) {
          // Keep the previous list visible when the API rejects only the filters.
          this.filterError.set(message);
        } else {
          this.expenses.set([]);
          this.error.set(message);
        }
      },
    });
  }
  private filters(): ExpenseFilters {
    const value = this.filterForm.getRawValue();
    return { category: value.category.trim() || undefined, from: value.from || undefined, to: value.to || undefined };
  }
  private clearFeedback(): void { this.message.set(''); this.error.set(''); }
  private handleCreateError(error: HttpErrorResponse): void {
    const problem = this.validationProblem(error);

    if (!problem) {
      this.error.set('The expense could not be saved. Check that the API is running.');
      return;
    }

    const unmatchedMessages: string[] = [];

    for (const [field, messages] of Object.entries(problem.errors)) {
      const controlName = field.toLowerCase() as ExpenseControlName;
      const control = this.expenseForm.controls[controlName];

      if (control) {
        control.setErrors({ ...control.errors, api: messages });
        control.markAsTouched();
      } else {
        unmatchedMessages.push(...messages);
      }
    }

    this.error.set(
      unmatchedMessages.length > 0
        ? unmatchedMessages.join(' ')
        : 'Please correct the highlighted fields.',
    );
  }

  private apiErrorMessage(error: HttpErrorResponse, fallback: string): string {
    const problem = this.validationProblem(error);
    return problem ? Object.values(problem.errors).flat().join(' ') || problem.title || fallback : fallback;
  }

  private validationProblem(error: HttpErrorResponse): ApiValidationProblem | null {
    const body: unknown = error.error;
    if (error.status !== 400 || typeof body !== 'object' || body === null || !('errors' in body)) return null;

    const errors = (body as { errors?: unknown }).errors;
    if (typeof errors !== 'object' || errors === null) return null;

    return body as ApiValidationProblem;
  }

  private dateInput(date: Date): string {
    return new Date(date.getTime() - date.getTimezoneOffset() * 60_000).toISOString().slice(0, 10);
  }
}

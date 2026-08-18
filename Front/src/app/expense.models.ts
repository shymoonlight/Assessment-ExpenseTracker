export interface Expense { id: number; amount: number; category: string; description: string; date: string; }
export type CreateExpenseRequest = Omit<Expense, 'id'>;
export interface ExpenseFilters { category?: string; from?: string; to?: string; }
export interface ExpenseSummary { total: number; summaryPerCategory: Record<string, number>; }
export interface ApiValidationProblem {
  title?: string;
  status?: number;
  errors: Record<string, string[]>;
}

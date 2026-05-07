import { Component, OnInit, inject } from "@angular/core";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { HttpClient } from "@angular/common/http";

// Mô hình dữ liệu khớp với Ticket.cs ở backend
interface Ticket {
  id: number;
  title: string;
  description: string;
  status: string;       // New | Analyzed | Reviewed
  category?: string;    // Technical | Billing | Account | Other
  priority?: string;    // Low | Medium | High
  createdAt: string;
}

interface Summary {
  total: number;
  analyzed: number;
  reviewed: number;
}

@Component({
  selector: "app-root",
  imports: [CommonModule, FormsModule],
  templateUrl: "./app.html",
  styleUrl: "./app.css"
})
export class App implements OnInit {
  private http = inject(HttpClient);
  private baseUrl = "http://localhost:5240/api/tickets";

  tickets: Ticket[] = [];
  selectedId = 0;
  summary: Summary = { total: 0, analyzed: 0, reviewed: 0 };

  newTicket = { title: "", description: "" };
  override = { category: "Technical", priority: "Medium" };

  loading = false;
  message = "";

  ngOnInit() {
    this.loadAll();
  }

  loadAll() {
    // Tải danh sách tickets
    this.http.get<Ticket[]>(this.baseUrl).subscribe({
      next: (data) => {
        this.tickets = data;
        if (!this.selectedId && data.length) this.selectedId = data[0].id;
      },
      error: () => { this.message = "Lỗi: Backend chưa chạy. Hãy chạy dotnet run."; }
    });

    // Tải thống kê
    this.http.get<Summary>(`${this.baseUrl}/summary`).subscribe({
      next: (s) => { this.summary = s; }
    });
  }

  createTicket() {
    if (!this.newTicket.title || !this.newTicket.description) {
      this.message = "Vui lòng nhập tiêu đề và mô tả.";
      return;
    }
    this.loading = true;
    this.http.post<Ticket>(this.baseUrl, this.newTicket).subscribe({
      next: (t) => {
        this.message = `Tạo ticket #${t.id} thành công!`;
        this.newTicket = { title: "", description: "" };
        this.selectedId = t.id;
        this.loadAll();
        this.loading = false;
      },
      error: () => { this.message = "Tạo thất bại."; this.loading = false; }
    });
  }

  analyze() {
    if (!this.selectedId) { this.message = "Chọn ticket trước."; return; }
    this.loading = true;
    this.http.post<Ticket>(`${this.baseUrl}/${this.selectedId}/analyze`, {}).subscribe({
      next: (t) => {
        this.message = `Phân loại: ${t.category} / ${t.priority}`;
        this.loadAll();
        this.loading = false;
      },
      error: () => { this.message = "Phân loại thất bại."; this.loading = false; }
    });
  }

  saveOverride() {
    if (!this.selectedId) { this.message = "Chọn ticket trước."; return; }
    this.loading = true;
    this.http.put<Ticket>(`${this.baseUrl}/${this.selectedId}/override`, this.override).subscribe({
      next: () => {
        this.message = `Đã ghi đè ticket #${this.selectedId}`;
        this.loadAll();
        this.loading = false;
      },
      error: () => { this.message = "Ghi đè thất bại."; this.loading = false; }
    });
  }
}

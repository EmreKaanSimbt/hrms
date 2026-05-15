import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { Observable, catchError, finalize, forkJoin, of } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../../core/auth.service';

type MenuSection =
  | 'leave-requests'
  | 'overtime-requests'
  | 'visa-document-requests'
  | 'payment-requests'
  | 'upcoming-birthdays'
  | 'employee-distribution'
  | 'official-holidays'
  | 'leave-info';

interface MenuItem {
  id: MenuSection;
  label: string;
}

interface EmployeeSummary {
  employeeNumber: number;
  fullName: string;
  department: string;
  title: string;
  status: string;
}

interface HrDataSourceStatus {
  connectionStringName: string;
  isConfigured: boolean;
  provider: string;
  notes: string;
}

interface LeaveRequestSummary {
  id: string;
  employeeName: string;
  department: string;
  leaveType: string;
  startDate: string;
  endDate: string;
  totalDays: number;
  status: string;
}

interface OvertimeRequestSummary {
  id: string;
  employeeName: string;
  department: string;
  workDate: string;
  hours: number;
  reason: string;
  status: string;
}

interface VisaDocumentRequestSummary {
  id: string;
  employeeName: string;
  country: string;
  purpose: string;
  requestedAt: string;
  status: string;
}

interface PaymentRequestSummary {
  id: string;
  requester: string;
  category: string;
  amount: number;
  currency: string;
  dueDate: string;
  status: string;
}

interface BirthdaySummary {
  employeeName: string;
  department: string;
  birthDate: string;
  daysUntil: number;
}

interface EmployeeDistributionSummary {
  department: string;
  employeeCount: number;
  percentage: number;
}

interface OfficialHolidaySummary {
  name: string;
  date: string;
  region: string;
  durationDays: number;
}

interface LeaveInfoSummary {
  employeeName: string;
  annualEntitlementDays: number;
  usedDays: number;
  pendingDays: number;
  remainingDays: number;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly http = inject(HttpClient);

  readonly menuItems: MenuItem[] = [
    { id: 'leave-requests', label: 'İzin talepleri' },
    { id: 'overtime-requests', label: 'Mesai talepleri' },
    { id: 'visa-document-requests', label: 'Vize belgesi talepleri' },
    { id: 'payment-requests', label: 'Ödeme talepleri' },
    { id: 'upcoming-birthdays', label: 'Yaklaşan doğum günleri' },
    { id: 'employee-distribution', label: 'Çalışan dağılımı' },
    { id: 'official-holidays', label: 'Resmi tatiller' },
    { id: 'leave-info', label: 'İzin bilgileri' }
  ];

  readonly user = this.authService.user;
  readonly employees = signal<EmployeeSummary[]>([]);
  readonly dataSourceStatus = signal<HrDataSourceStatus | null>(null);
  readonly activeMenu = signal<MenuSection>('leave-requests');
  readonly leaveRequests = signal<LeaveRequestSummary[]>([]);
  readonly overtimeRequests = signal<OvertimeRequestSummary[]>([]);
  readonly visaDocumentRequests = signal<VisaDocumentRequestSummary[]>([]);
  readonly paymentRequests = signal<PaymentRequestSummary[]>([]);
  readonly upcomingBirthdays = signal<BirthdaySummary[]>([]);
  readonly employeeDistribution = signal<EmployeeDistributionSummary[]>([]);
  readonly officialHolidays = signal<OfficialHolidaySummary[]>([]);
  readonly leaveInfo = signal<LeaveInfoSummary[]>([]);

  readonly selectedMenuItem = computed(() =>
    this.menuItems.find((item) => item.id === this.activeMenu()) ?? this.menuItems[0]
  );

  readonly activeCount = computed(() =>
    this.employees().filter((employee) => employee.status === 'Active').length
  );
  readonly departmentCount = computed(() =>
    this.employeeDistribution().length || new Set(this.employees().map((employee) => employee.department)).size
  );
  readonly openRequestCount = computed(() => {
    const statuses = [
      ...this.leaveRequests().map((request) => request.status),
      ...this.overtimeRequests().map((request) => request.status),
      ...this.visaDocumentRequests().map((request) => request.status),
      ...this.paymentRequests().map((request) => request.status)
    ];

    return statuses.filter((status) => this.isOpenStatus(status)).length;
  });
  readonly totalRemainingLeaveDays = computed(() =>
    this.leaveInfo().reduce((total, item) => total + item.remainingDays, 0)
  );

  loading = true;
  workspaceLoading = true;
  errorMessage = '';
  workspaceErrorMessage = '';

  ngOnInit(): void {
    this.authService.loadProfile().subscribe({
      error: () => this.authService.logout()
    });

    this.loadEmployees();
    this.loadHrWorkspace();
  }

  selectMenu(id: MenuSection): void {
    this.activeMenu.set(id);
  }

  formatDate(value: string): string {
    const [year, month, day] = value.split('-');

    return year && month && day ? `${day}.${month}.${year}` : value;
  }

  formatMoney(amount: number, currency: string): string {
    return new Intl.NumberFormat('tr-TR', {
      style: 'currency',
      currency,
      maximumFractionDigits: 0
    }).format(amount);
  }

  logout(): void {
    this.authService.logout();
  }

  private loadEmployees(): void {
    this.http.get<EmployeeSummary[]>(this.apiUrl('/api/employees'))
      .pipe(
        catchError(() => {
          this.errorMessage = 'Employee data could not be loaded.';
          return of([]);
        }),
        finalize(() => this.loading = false)
      )
      .subscribe((employees) => this.employees.set(employees));
  }

  private loadHrWorkspace(): void {
    forkJoin({
      dataSourceStatus: this.getHrData<HrDataSourceStatus | null>('/api/hr/data-source', null),
      leaveRequests: this.getHrData<LeaveRequestSummary[]>('/api/hr/leave-requests', []),
      overtimeRequests: this.getHrData<OvertimeRequestSummary[]>('/api/hr/overtime-requests', []),
      visaDocumentRequests: this.getHrData<VisaDocumentRequestSummary[]>('/api/hr/visa-document-requests', []),
      paymentRequests: this.getHrData<PaymentRequestSummary[]>('/api/hr/payment-requests', []),
      upcomingBirthdays: this.getHrData<BirthdaySummary[]>('/api/hr/upcoming-birthdays', []),
      employeeDistribution: this.getHrData<EmployeeDistributionSummary[]>('/api/hr/employee-distribution', []),
      officialHolidays: this.getHrData<OfficialHolidaySummary[]>('/api/hr/official-holidays', []),
      leaveInfo: this.getHrData<LeaveInfoSummary[]>('/api/hr/leave-info', [])
    })
      .pipe(finalize(() => this.workspaceLoading = false))
      .subscribe((workspace) => {
        this.dataSourceStatus.set(workspace.dataSourceStatus);
        this.leaveRequests.set(workspace.leaveRequests);
        this.overtimeRequests.set(workspace.overtimeRequests);
        this.visaDocumentRequests.set(workspace.visaDocumentRequests);
        this.paymentRequests.set(workspace.paymentRequests);
        this.upcomingBirthdays.set(workspace.upcomingBirthdays);
        this.employeeDistribution.set(workspace.employeeDistribution);
        this.officialHolidays.set(workspace.officialHolidays);
        this.leaveInfo.set(workspace.leaveInfo);
      });
  }

  private getHrData<T>(path: string, fallback: T): Observable<T> {
    return this.http.get<T>(this.apiUrl(path)).pipe(
      catchError(() => {
        this.workspaceErrorMessage = 'HR workspace data could not be loaded.';
        return of(fallback);
      })
    );
  }

  private apiUrl(path: string): string {
    return `${environment.apiUrl}${path}`;
  }

  private isOpenStatus(status: string): boolean {
    const normalized = status.toLowerCase();

    return normalized.includes('pending')
      || normalized.includes('preparation')
      || normalized.includes('review');
  }
}

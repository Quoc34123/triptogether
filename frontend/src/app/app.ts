import { Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterOutlet } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { catchError, finalize, forkJoin, of } from 'rxjs';
import { HealthService } from './core/http/health.service';

@Component({
  imports: [RouterOutlet, MatButtonModule, MatCardModule],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App implements OnInit {
  private readonly health = inject(HealthService);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly api = signal('Chưa kiểm tra');
  protected readonly database = signal('Chưa kiểm tra');
  protected readonly loading = signal(false);

  ngOnInit() {
    this.refresh();
  }

  protected refresh() {
    if (this.loading()) return;
    this.loading.set(true);
    forkJoin({
      live: this.health.live().pipe(catchError(() => of(null))),
      ready: this.health.ready().pipe(catchError(() => of(null))),
    })
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.loading.set(false)))
      .subscribe(({ live, ready }) => {
        this.api.set(live?.status === 'Healthy' ? 'Hoạt động' : 'Không kết nối được');
        this.database.set(ready?.status === 'Healthy' ? 'Sẵn sàng' : 'Chưa sẵn sàng');
      });
  }
}

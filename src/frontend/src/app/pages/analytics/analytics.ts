import { Component, ElementRef, ViewChild, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Chart, BarController, BarElement, CategoryScale, LinearScale, Tooltip } from 'chart.js';
import { LinkApiError, LinkService } from '../../services/link.service';
import { LinkStatsResponse } from '../../models/link.models';

Chart.register(BarController, BarElement, CategoryScale, LinearScale, Tooltip);

@Component({
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './analytics.html',
  styleUrl: './analytics.scss',
})
export class Analytics {
  private readonly route = inject(ActivatedRoute);
  private readonly linkService = inject(LinkService);
  protected readonly stats = signal<LinkStatsResponse | null>(null);
  protected readonly error = signal('');
  protected readonly loading = signal(true);

  @ViewChild('chartCanvas') chartCanvas?: ElementRef<HTMLCanvasElement>;
  private chart?: Chart;

  constructor() {
    const code = this.route.snapshot.paramMap.get('code');
    if (!code) {
      this.error.set('Missing link code');
      this.loading.set(false);
      return;
    }

    this.linkService.stats(code).subscribe({
      next: (stats) => {
        this.stats.set(stats);
        this.loading.set(false);
        queueMicrotask(() => this.renderChart());
      },
      error: (error: LinkApiError) => {
        this.error.set(error.message);
        this.loading.set(false);
      },
    });
  }

  private renderChart(): void {
    if (!this.chartCanvas || !this.stats()) return;
    this.chart?.destroy();
    this.chart = new Chart(this.chartCanvas.nativeElement, {
      type: 'bar',
      data: {
        labels: this.stats()!.dailyClicks.map((item) =>
          new Date(item.date).toLocaleDateString(undefined, { month: 'short', day: 'numeric' }),
        ),
        datasets: [
          {
            data: this.stats()!.dailyClicks.map((item) => item.count),
            backgroundColor: '#18181b',
            borderRadius: 0,
          },
        ],
      },
      options: {
        responsive: true,
        plugins: { tooltip: { enabled: true } },
        scales: {
          x: { grid: { display: false } },
          y: { beginAtZero: true, ticks: { precision: 0 } },
        },
      },
    });
  }
}

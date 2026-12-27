import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { toDataURL } from 'qrcode';
import { environment } from '../../../environments/environment';
import { ShortLinkResponse } from '../../models/link.models';
import { LinkApiError, LinkService } from '../../services/link.service';

@Component({
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.scss'
})
export class Home {
  private readonly fb = inject(FormBuilder);
  private readonly linkService = inject(LinkService);

  protected readonly links = signal<ShortLinkResponse[]>([]);
  protected readonly loading = signal(false);
  protected readonly error = signal('');
  protected readonly toast = signal('');
  protected readonly qrCode = signal('');
  protected readonly qrLink = signal<ShortLinkResponse | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    longUrl: ['', [Validators.required, (control: AbstractControl): ValidationErrors | null => {
      try {
        const url = new URL(control.value);
        return url.protocol === 'http:' || url.protocol === 'https:' ? null : { scheme: true };
      } catch {
        return { url: true };
      }
    }]],
    customAlias: [''],
    expiresAt: ['']
  });

  constructor() {
    this.loadLinks();
  }

  protected loadLinks(): void {
    this.loading.set(true);
    this.linkService.list().subscribe({
      next: (response) => this.links.set(response.items),
      error: (error: LinkApiError) => this.error.set(error.message),
      complete: () => this.loading.set(false)
    });
  }

  protected create(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const request = {
      longUrl: value.longUrl,
      customAlias: value.customAlias || undefined,
      expiresAt: value.expiresAt ? new Date(value.expiresAt).toISOString() : undefined
    };

    this.loading.set(true);
    this.linkService.create(request).subscribe({
      next: () => {
        this.form.reset();
        this.showToast('Short link created');
        this.loadLinks();
      },
      error: (error: LinkApiError) => {
        this.error.set(error.message);
        this.loading.set(false);
      }
    });
  }

  protected deleteLink(link: ShortLinkResponse): void {
    if (!window.confirm(`Delete /${link.shortCode}?`)) return;
    this.linkService.delete(link.shortCode).subscribe({
      next: () => {
        this.links.update((items) => items.filter((item) => item.id !== link.id));
        this.showToast('Short link deleted');
      },
      error: (error: LinkApiError) => this.error.set(error.message)
    });
  }

  protected async copy(link: ShortLinkResponse): Promise<void> {
    await navigator.clipboard.writeText(this.shortUrl(link));
    this.showToast('Copied to clipboard');
  }

  protected async openQr(link: ShortLinkResponse): Promise<void> {
    this.qrLink.set(link);
    this.qrCode.set(await toDataURL(this.shortUrl(link), { width: 280, margin: 1 }));
  }

  protected closeQr(): void {
    this.qrLink.set(null);
    this.qrCode.set('');
  }

  protected shortUrl(link: ShortLinkResponse): string {
    return `${environment.apiBaseUrl}${link.shortUrl}`;
  }

  private showToast(message: string): void {
    this.toast.set(message);
    window.setTimeout(() => this.toast.set(''), 3000);
  }
}

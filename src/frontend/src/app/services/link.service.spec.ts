import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { LinkService } from './link.service';

describe('LinkService', () => {
  let service: LinkService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), LinkService],
    });
    service = TestBed.inject(LinkService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('posts creates', () => {
    service.create({ longUrl: 'https://example.com' }).subscribe();
    const request = http.expectOne(
      (req) => req.method === 'POST' && req.url.endsWith('/api/links'),
    );
    request.flush({});
  });

  it('gets lists', () => {
    service.list().subscribe();
    const request = http.expectOne((req) => req.method === 'GET' && req.url.includes('/api/links'));
    request.flush({ items: [], page: 1, pageSize: 20, totalCount: 0 });
  });

  it('gets stats', () => {
    service.stats('abc').subscribe();
    const request = http.expectOne(
      (req) => req.method === 'GET' && req.url.endsWith('/api/links/abc/stats'),
    );
    request.flush({});
  });

  it('deletes links', () => {
    service.delete('abc').subscribe();
    const request = http.expectOne(
      (req) => req.method === 'DELETE' && req.url.endsWith('/api/links/abc'),
    );
    request.flush(null);
  });

  it('maps RFC 7807 404 errors', () => {
    service.stats('missing').subscribe({
      error: (error) => expect(error.status).toBe(404),
    });
    http
      .expectOne((req) => req.url.endsWith('/stats'))
      .flush(
        { title: 'Not Found', detail: 'Missing', status: 404 },
        { status: 404, statusText: 'Not Found' },
      );
  });
});

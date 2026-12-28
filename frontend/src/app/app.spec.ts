import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { App } from './app';

describe('App health dashboard', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
  });

  afterEach(() => TestBed.inject(HttpTestingController).verify());

  it('shows API and database readiness from the API', async () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);
    http.expectOne('/api/health/live').flush({ status: 'Healthy' });
    http.expectOne('/api/health/ready').flush({ status: 'Healthy' });
    await fixture.whenStable();
    expect(fixture.nativeElement.textContent).toContain('TripTogether');
    expect(fixture.nativeElement.textContent).toContain('Hoạt động');
    expect(fixture.nativeElement.textContent).toContain('Sẵn sàng');
  });

  it('distinguishes a live API from an unavailable database', async () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);
    http.expectOne('/api/health/live').flush({ status: 'Healthy' });
    http.expectOne('/api/health/ready').flush(
      { status: 'Unhealthy' },
      { status: 503, statusText: 'Service Unavailable' },
    );
    await fixture.whenStable();
    expect(fixture.nativeElement.textContent).toContain('Hoạt động');
    expect(fixture.nativeElement.textContent).toContain('Chưa sẵn sàng');
  });
});

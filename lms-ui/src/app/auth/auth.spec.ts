import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { User, UserRole } from '../models/user.model';
import { AuthService } from '../services/auth';
import { CourseService } from '../services/course';
import { adminGuard, authGuard } from './auth.guards';
import { authInterceptor } from './auth.interceptor';

@Component({ template: '' })
class Page {}

const learner: User = {
  id: '1',
  name: 'Learner',
  email: 'learner@devlearn.com',
  role: UserRole.Learner,
  createdAt: '',
  updatedAt: '',
};

describe('auth', () => {
  let auth: AuthService;
  let http: HttpTestingController;
  let router: Router;

  const loginAs = (user: User) => {
    auth.login({ email: user.email, password: 'secret' }).subscribe();
    http.expectOne((r) => r.url.endsWith('/api/Auth/login')).flush({ token: 'abc' });
    http.expectOne((r) => r.url.endsWith('/api/Auth/me')).flush(user);
  };

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        provideRouter([
          { path: 'login', component: Page },
          { path: 'courses', component: Page, canActivate: [authGuard] },
          { path: 'manage-courses', component: Page, canActivate: [authGuard, adminGuard] },
        ]),
      ],
    });
    auth = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
  });

  afterEach(() => http.verify());

  it('logs in, then sends the token on API calls', () => {
    loginAs(learner);
    expect(auth.currentUser()).toEqual(learner);

    TestBed.inject(CourseService).getCourses().subscribe();
    const request = http.expectOne((r) => r.url.endsWith('/api/Course'));
    expect(request.request.headers.get('Authorization')).toBe('Bearer abc');
    request.flush([]);
  });

  it('clears the session when the API returns 401', () => {
    loginAs(learner);

    TestBed.inject(CourseService).getCourses().subscribe({ error: () => {} });
    http
      .expectOne((r) => r.url.endsWith('/api/Course'))
      .flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(auth.currentUser()).toBeNull();
    expect(auth.token()).toBeNull();
  });

  it('sends logged-out users to login with a return url', async () => {
    await router.navigateByUrl('/courses');
    expect(router.url).toBe('/login?returnUrl=%2Fcourses');
  });

  it('keeps learners out of admin pages', async () => {
    loginAs(learner);
    await router.navigateByUrl('/manage-courses');
    expect(router.url).toBe('/courses');
  });

  it('lets admins into admin pages', async () => {
    loginAs({ ...learner, role: UserRole.Admin });
    await router.navigateByUrl('/manage-courses');
    expect(router.url).toBe('/manage-courses');
  });
});

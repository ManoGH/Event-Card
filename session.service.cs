import { Injectable, computed, signal } from '@angular/core';

export interface UserSession {
  name: string;
  email: string;
  role: 'attendee' | 'organizer';
}

@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly userSignal = signal<UserSession | null>(this.loadInitialSession());

  readonly currentUser = this.userSignal.asReadonly();
  readonly isAuthenticated = computed(() => this.userSignal() !== null);

  setUser(user: UserSession): void {
    this.userSignal.set(user);
    sessionStorage.setItem('event_session', JSON.stringify(user));
  }

  clearSession(): void {
    this.userSignal.set(null);
    sessionStorage.removeItem('event_session');
  }

  private loadInitialSession(): UserSession | null {
    try {
      const raw = sessionStorage.getItem('event_session');
      return raw ? (JSON.parse(raw) as UserSession) : null;
    } catch {
      return null;
    }
  }
}

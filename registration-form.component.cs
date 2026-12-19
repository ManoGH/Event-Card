import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { SessionService } from './session.service';

@Component({
  selector: 'app-registration-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <form [formGroup]="form" (ngSubmit)="onSubmit()">
      <label>
        Full Name
        <input type="text" formControlName="name" />
      </label>
      @if (form.controls.name.touched && form.controls.name.invalid) {
        <small class="error">Name must be at least 2 characters.</small>
      }

      <label>
        Email
        <input type="email" formControlName="email" />
      </label>
      @if (form.controls.email.touched && form.controls.email.invalid) {
        <small class="error">Enter a valid email address.</small>
      }

      <label>
        Role
        <select formControlName="role">
          <option value="attendee">Attendee</option>
          <option value="organizer">Organizer</option>
        </select>
      </label>

      <button type="submit" [disabled]="form.invalid">Complete Registration</button>
    </form>
  `,
})
export class RegistrationFormComponent {
  private readonly fb = inject(FormBuilder);
  private readonly session = inject(SessionService);
  private readonly router = inject(Router);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.email]],
    role: ['attendee' as 'attendee' | 'organizer', Validators.required],
  });

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.session.setUser(this.form.getRawValue());
    void this.router.navigate(['/attendance']);
  }
}

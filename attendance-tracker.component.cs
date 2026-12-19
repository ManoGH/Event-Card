import { ChangeDetectionStrategy, Component, computed, signal } from '@angular/core';

export interface AttendeeRecord {
  id: string;
  name: string;
  checkedIn: boolean;
}

@Component({
  selector: 'app-attendance-tracker',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section>
      <h2>Attendance: {{ checkedInCount() }} / {{ attendees().length }}</h2>
      <ul>
        @for (person of attendees(); track person.id) {
          <li>
            <label>
              <input
                type="checkbox"
                [checked]="person.checkedIn"
                (change)="toggleCheckIn(person.id)"
              />
              {{ person.name }}
            </label>
          </li>
        }
      </ul>
    </section>
  `,
})
export class AttendanceTrackerComponent {
  readonly attendees = signal<AttendeeRecord[]>([
    { id: 'u1', name: 'Ananya Rao', checkedIn: true },
    { id: 'u2', name: 'Karthik Reddy', checkedIn: false },
  ]);

  readonly checkedInCount = computed(
    () => this.attendees().filter((a) => a.checkedIn).length
  );

  toggleCheckIn(id: string): void {
    this.attendees.update((list) =>
      list.map((item) => (item.id === id ? { ...item, checkedIn: !item.checkedIn } : item))
    );
  }
}

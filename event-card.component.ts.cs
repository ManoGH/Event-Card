// event-card.component.ts
import { ChangeDetectionStrategy, Component, input, model, output } from '@angular/core';
import { FormsModule } from '@angular/forms';

export interface EventItem {
  id: string;
  title: string;
  date: string;
  location: string;
  capacity: number;
}

@Component({
  selector: 'app-event-card',
  standalone: true,
  imports: [FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <article class="event-card">
      <label>
        Event Title
        <input type="text" [(ngModel)]="event().title" />
      </label>

      <label>
        Date
        <input type="date" [(ngModel)]="event().date" />
      </label>

      <label>
        Location
        <input type="text" [(ngModel)]="event().location" />
      </label>

      <label>
        Capacity
        <input type="number" min="1" [(ngModel)]="event().capacity" />
      </label>

      <div class="actions">
        <button type="button" (click)="select.emit(event())">Manage Event</button>
        @if (isRegistered()) {
          <span class="badge">Registered</span>
        }
      </div>
    </article>
  `,
})
export class EventCardComponent {
  // Two-way bindable from parent via [(event)]="selectedEvent"
  event = model.required<EventItem>();
  isRegistered = input<boolean>(false);
  select = output<EventItem>();
}

import { ChangeDetectionStrategy, Component, output } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { RouterLink, RouterLinkActive } from '@angular/router';

interface NavigationItem {
  readonly label: string;
  readonly icon: string;
  readonly route: string;
}

@Component({
  selector: 'app-sidebar',
  imports: [MatIconModule, MatListModule, RouterLink, RouterLinkActive],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SidebarComponent {
  readonly navigationSelected = output<void>();

  protected readonly primaryNavigation: readonly NavigationItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/dashboard' },
    { label: 'Students', icon: 'school', route: '/students' },
    { label: 'Courses', icon: 'menu_book', route: '/courses' },
    { label: 'Subjects', icon: 'auto_stories', route: '/subjects' },
    { label: 'Lecturers', icon: 'groups', route: '/lecturers' },
    { label: 'Lectures', icon: 'calendar_month', route: '/lectures' },
    { label: 'Attendance', icon: 'fact_check', route: '/attendance' },
    { label: 'Examinations', icon: 'assignment', route: '/examinations' },
    { label: 'Lecture halls', icon: 'meeting_room', route: '/lecture-halls' },
    { label: 'Users', icon: 'manage_accounts', route: '/users' },
    { label: 'Reports', icon: 'analytics', route: '/reports' },
    { label: 'Notifications', icon: 'notifications', route: '/notifications' },
  ];
}

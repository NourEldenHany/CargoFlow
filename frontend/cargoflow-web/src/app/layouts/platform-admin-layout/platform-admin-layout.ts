import { Component, inject } from '@angular/core';
import { ActivatedRoute, NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';

@Component({
  selector: 'app-platform-admin-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './platform-admin-layout.html',
  styleUrl: './platform-admin-layout.scss'
})
export class PlatformAdminLayout {
  private _activatedRoute = inject(ActivatedRoute);
  private _router = inject(Router);
  childRoute = this._activatedRoute.firstChild;
  breadcrumb = '';
  constructor() {
    this._router.events
      .pipe(
        filter(event => event instanceof NavigationEnd)
      )
      .subscribe(() => {
        const childRoute = this._activatedRoute.firstChild;
        this.breadcrumb=childRoute?.snapshot.data['breadcrumb']??"Dashboard"
      });
  }
  
}

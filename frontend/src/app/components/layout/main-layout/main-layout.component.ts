import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthState } from '../../../state/auth.state';
import { CatalogosState } from '../../../state/catalogos.state';
import { NotificacionState } from '../../../state/notificacion.state';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './main-layout.component.html',
})
export class MainLayoutComponent {
  readonly authState = inject(AuthState);
  readonly notificacionState = inject(NotificacionState);
  private readonly catalogosState = inject(CatalogosState);
  private readonly router = inject(Router);

  cerrarSesion(): void {
    this.authState.cerrarSesion();
    this.catalogosState.limpiar();
    this.notificacionState.limpiar();
    void this.router.navigate(['/login']);
  }
}

import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ModalSesionExpiradaComponent } from './components/ui/modal-sesion-expirada/modal-sesion-expirada.component';
import { AuthState } from './state/auth.state';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, ModalSesionExpiradaComponent],
  templateUrl: './app.html',
})
export class App {
  readonly authState = inject(AuthState);
}

import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { API_ENDPOINTS } from '../../api/endpoints';
import { useHttpMutation } from '../../api/http';
import { LoginFormComponent } from '../../components/ui/login-form/login-form.component';
import { AuthState } from '../../state/auth.state';
import { NotificacionState } from '../../state/notificacion.state';
import type { LoginRequest, LoginResponse } from '../../utils/models/logistica.models';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [LoginFormComponent],
  templateUrl: './login.page.html',
})
export class LoginPageComponent {
  private readonly authState = inject(AuthState);
  private readonly notificacionState = inject(NotificacionState);
  private readonly router = inject(Router);
  private readonly loginMutation = useHttpMutation();

  readonly cargando = this.loginMutation.sending;
  readonly errorMensaje = signal<string | null>(null);

  iniciarSesion(credenciales: LoginRequest): void {
    this.errorMensaje.set(null);
    this.notificacionState.limpiar();

    this.loginMutation.sendRequest<LoginResponse>(
      API_ENDPOINTS.auth.login,
      'POST',
      (respuesta) => {
        this.authState.establecerSesion(respuesta);
        void this.router.navigate(['/envios']);
      },
      (err) => {
        this.errorMensaje.set(err.message);
      },
      credenciales,
    );
  }
}

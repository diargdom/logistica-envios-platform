import { Component, inject, input, output } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import type { LoginRequest } from '../../../utils/models/logistica.models';

@Component({
  selector: 'app-login-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './login-form.component.html',
})
export class LoginFormComponent {
  readonly cargando = input<boolean>(false);
  readonly errorMensaje = input<string | null>(null);
  readonly enviar = output<LoginRequest>();

  private readonly fb = inject(FormBuilder);

  readonly form = this.fb.nonNullable.group({
    nombreUsuario: ['', [Validators.required]],
    password: ['', [Validators.required]],
  });

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    this.enviar.emit({
      nombreUsuario: raw.nombreUsuario.trim(),
      password: raw.password,
    });
  }
}

import { CommonModule, CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import type { EnvioDetalle } from '../../../utils/models/logistica.models';

@Component({
  selector: 'app-documento-remesa',
  standalone: true,
  imports: [CommonModule, CurrencyPipe, DatePipe, DecimalPipe],
  templateUrl: './documento-remesa.component.html',
})
export class DocumentoRemesaComponent {
  readonly envio = input.required<EnvioDetalle>();
  readonly cerrar = output<void>();

  imprimir(): void {
    window.print();
  }
}

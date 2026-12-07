import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ClienteService } from './cliente.service';
import { Cliente } from './cliente';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html'
})
export class AppComponent implements OnInit {
  clientes: Cliente[] = [];
  nuevo: Cliente = this.vacio();
  error = '';
  guardando = false;

  constructor(private servicio: ClienteService) {}

  ngOnInit(): void {
    this.listar();
  }

  vacio(): Cliente {
    return { nombres: '', apellidos: '', direccion: '', telefono: '', cedula: '', correo: '' };
  }

  listar(): void {
    this.servicio.listar().subscribe({
      next: datos => { this.clientes = datos; this.error = ''; },
      error: () => this.error = 'No se pudo cargar la lista de clientes.'
    });
  }

  guardar(): void {
    this.guardando = true;
    this.servicio.guardar(this.nuevo).subscribe({
      next: () => {
        this.nuevo = this.vacio();
        this.guardando = false;
        this.listar();
      },
      error: () => {
        this.guardando = false;
        this.error = 'No se pudo guardar el cliente.';
      }
    });
  }
}

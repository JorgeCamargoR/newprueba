import { Component ,inject,OnInit} from '@angular/core';
import { Paciente, Pacientes } from '../paciente.models';

import {MatTableModule} from '@angular/material/table';
import { PacientesServiceService } from '../pacientes-service.service';

@Component({
  selector: 'app-indice-pacientes-component',
  standalone: true,
  imports: [MatTableModule],
  templateUrl: './indice-pacientes-component.component.html',
  styleUrl: './indice-pacientes-component.component.css'
})

export class IndicePacientesComponentComponent implements OnInit{

  displayedColumns: string[] = ['documento', 'nombre', 'estado'];
  dataSource = [{'documento':'1234','nombre':'Juan','estado':'activo'},
    {'documento':'12342423','nombre':'Juana','estado':'inactivo'}
  ];
  pacienteService :PacientesServiceService = inject(PacientesServiceService);

  pacientes:Paciente[]=[];
  ngOnInit() {
    this.pacienteService.getpacientes().subscribe({
      next: data => this.pacientes = data,
      error: err => console.error(err)
    });
  }

  getpacientes(){
    this.pacienteService
  }

}

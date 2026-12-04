import { Component , Inject, inject, OnInit} from '@angular/core';
import { FormBuilder, FormGroup , Validators} from '@angular/forms';
import {FormsModule,ReactiveFormsModule} from '@angular/forms';

import { Paciente } from '../paciente.models';
import {MatFormFieldModule,  MatFormFieldControl,
  MatFormField,} from '@angular/material/form-field';
import {MatIconModule} from '@angular/material/icon';
import {MatInputModule} from '@angular/material/input';

import { PacientesServiceService } from '../pacientes-service.service';
@Component({
  selector: 'app-create-pacientes-component',
  standalone: true,
  imports: [MatFormFieldModule,MatFormFieldModule,MatIconModule,MatInputModule,
    MatFormField,FormsModule,ReactiveFormsModule],
  templateUrl: './create-pacientes-component.component.html',
  styleUrl: './create-pacientes-component.component.css'
})
export class CreatePacientesComponentComponent implements OnInit{

  pacienteService :PacientesServiceService = inject(PacientesServiceService);

  formpaciente: FormBuilder = new FormBuilder;
documento: any;

myform = this.fb.group({
  documento:[''],
  nombre:[''],
  estado:['']
})
  
  constructor(private fb: FormBuilder){
    
  }

  ngOnInit(){
    
  }
  

   guardarpaciente():void{
    console.log('datos paciente',this.myform);

    let  data = this.myform.value;

    this.pacienteService.savePaciente(data).subscribe((paciente)=>
    {
      if(paciente){
        console.log('seguardo',paciente)
      }
    },error=>{
      console.log('ERROR');
    }
    );
  }
}

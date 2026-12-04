import { Routes } from '@angular/router';
import { IndicePacientesComponentComponent} from './indice-pacientes-component/indice-pacientes-component.component';
import { CreatePacientesComponentComponent } from './create-pacientes-component/create-pacientes-component.component';
export const routes: Routes = [
    {
        'path':'',
        component: IndicePacientesComponentComponent
    },
    {
        'path':'nuevopaciente',
        component: CreatePacientesComponentComponent
    }

];

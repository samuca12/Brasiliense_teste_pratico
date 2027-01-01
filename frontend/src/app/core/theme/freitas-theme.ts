import AuraBase from '@primeuix/themes/aura/base';
import Button from '@primeuix/themes/aura/button';
import ConfirmDialog from '@primeuix/themes/aura/confirmdialog';
import DataTable from '@primeuix/themes/aura/datatable';
import Dialog from '@primeuix/themes/aura/dialog';
import InputText from '@primeuix/themes/aura/inputtext';
import Paginator from '@primeuix/themes/aura/paginator';
import Toast from '@primeuix/themes/aura/toast';

const FreitasTheme = {
  ...AuraBase,
  components: {
    button: Button,
    confirmdialog: ConfirmDialog,
    datatable: DataTable,
    dialog: Dialog,
    inputtext: InputText,
    paginator: Paginator,
    toast: Toast
  }
};

export default FreitasTheme;
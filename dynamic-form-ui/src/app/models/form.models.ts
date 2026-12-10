
export interface FormDefinition {
  formId: string;
  title: string;
  description?: string;
  version: number;
  fields: FormField[];
}

export interface FormField {
  name: string;
  label: string;
  type: string;
  required: boolean;
  placeholder?: string;

  minLength?: number;
  maxLength?: number;
  pattern?: string;

  options?: FieldOption[];

  multiple?: boolean;
  maxSelections?: number;

  acceptedFileTypes?: string[];
  maxFileSizeMB?: number;
}

export interface FieldOption {
  label: string;
  value: string;
}

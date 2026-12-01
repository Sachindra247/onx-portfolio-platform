export const certificationStatuses = [
  "Complete",
  "InProgress",
  "Pending",
  "Tbd",
  "Expired",
  "Archived",
] as const;

export type CertificationStatus = (typeof certificationStatuses)[number];

export type CertificationsSection =
  | "overview"
  | "certifications"
  | "people"
  | "gaps"
  | "expiring"
  | "vendors";

export interface CertificationDto {
  id: string;

  certificationPersonId: string | null;
  personApplicationUserId: string | null;

  personName: string;
  personEmail: string | null;

  managerCertificationPersonId: string | null;
  managerApplicationUserId: string | null;
  managerName: string | null;
  managerEmail: string | null;

  certificationName: string;
  status: CertificationStatus;
  assignedDate: string | null;
  dateCompleted: string | null;
  expiryDate: string | null;
  practiceLead: string | null;
  rebateImpact: string | null;
  notes: string | null;
  vendorId: string;
  vendorName: string;
  createdAtUtc: string;
  updatedAtUtc: string;
  program?: string | null;
  category?: string | null;
  certificationType?: string | null;
  location?: string | null;
  fee?: string | null;
}

export interface CertificationRequest {
  certificationPersonId: string | null;
  personApplicationUserId: string | null;

  personName: string;
  personEmail: string | null;

  managerCertificationPersonId: string | null;
  managerApplicationUserId: string | null;
  managerName: string | null;
  managerEmail: string | null;

  certificationName: string;
  program: string | null;
  category: string | null;
  certificationType?: string | null;
  fee: string | null;
  location: string | null;
  status: CertificationStatus;
  assignedDate: string | null;
  dateCompleted: string | null;
  expiryDate: string | null;
  practiceLead: string | null;
  rebateImpact: string | null;
  notes: string | null;
  vendorId: string;
}

export interface CertificationFormValues {
  certificationPersonId: string;
  personApplicationUserId: string;

  personName: string;
  personEmail: string;

  managerCertificationPersonId: string;
  managerApplicationUserId: string;
  managerName: string;
  managerEmail: string;

  certificationName: string;
  program: string;
  category: string;
  certificationType: string;
  fee: string;
  location: string;
  status: CertificationStatus;
  assignedDate: string;
  dateCompleted: string;
  expiryDate: string;
  practiceLead: string;
  rebateImpact: string;
  notes: string;
  vendorId: string;
}

export interface CertificationPersonLookupDto {
  certificationPersonId: string | null;
  applicationUserId: string | null;

  name: string;
  email: string | null;

  managerCertificationPersonId: string | null;
  managerApplicationUserId: string | null;
  managerName: string | null;
  managerEmail: string | null;

  isApplicationUser: boolean;
}

export interface CertificationVendorDto {
  id: string;
  name: string;
  isActive: boolean;

  // Partnership information
  partnershipTier?: string | null;
  partnershipStatus?: string | null;
  primaryPartnerManagerId?: string | null;
  partnershipBenefits?: string | null;
  partnerPrograms?: string | null;

  // Structured vendor benefits
  discountPercentage?: number | null;
  rebatePercentage?: number | null;
  dealRegistrationAvailable?: boolean | null;
  dealRegistrationConditions?: string | null;
  spiffAvailable?: boolean | null;
}

export interface CertificationSummary {
  vendorCount: number;
  certificationCount: number;
  peopleCount: number;
  gapCount: number;
  expiringWithin90Days: number;
}

export interface CertificationVendorSummary {
  vendorId: string;
  vendorName: string;
  certificationCount: number;
  peopleCount: number;
  completedCount: number;
  inProgressCount: number;
}

export interface CertificationStatusSummary {
  status: CertificationStatus;
  count: number;
}

export type CertificationSortField =
  | "personName"
  | "vendorName"
  | "certificationName"
  | "program"
  | "category"
  | "certificationType"
  | "location"
  | "fee"
  | "status"
  | "assignedDate"
  | "dateCompleted"
  | "expiryDate"
  | "practiceLead";

export type SortDirection = "ascending" | "descending";

export type CertificationImportAction =
  | "Update"
  | "Archive"
  | "New"
  | "Invalid";

export interface CertificationImportPreviewRowDto {
  rowNumber: number;
  action: CertificationImportAction;
  certificationId: string | null;
  personName: string;
  personEmail: string | null;
  vendorName: string;
  program: string | null;
  certificationName: string;
  status: string;
  category: string | null;
  certificationType?: string | null;
  certificationTypeSpecified?: boolean;
  location: string | null;
  fee: string | null;
  dateCompleted: string | null;
  expiryDate: string | null;
  practiceLead: string | null;
  rebateImpact: string | null;
  notes: string | null;
  isValid: boolean;
  errors: string[];
  warnings: string[];
}

export interface CertificationImportPreviewDto {
  totalRows: number;
  validRows: number;
  errorRows: number;
  newRecords: number;
  updates: number;
  archives: number;
  rows: CertificationImportPreviewRowDto[];
}

export interface CertificationImportResultDto {
  totalRows: number;
  created: number;
  updated: number;
  archived: number;
  totalChanged: number;
  createdCertificationIds: string[];
}

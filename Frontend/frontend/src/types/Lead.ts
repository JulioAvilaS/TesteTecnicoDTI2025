export enum LeadStatus {
    Pending = 'Pending',
    Accepted = 'Accepted',
    Declined = 'Declined',
}

export interface InvitedLeadDto {
    id: number;
    contactFirstName: string;
    dateCreated: string; 
    suburb: string;
    category: string;
    description: string;
    price: number; 
}

export interface AcceptedLeadDto {
    id: number;
    suburb: string;
    dateCreated: string; 
    category: string;
    description: string;
    contactFullName: string;
    contactPhoneNumber: string;
    contactEmail: string;
    finalPrice: number; 
}

export interface AcceptLeadCommand {
    leadId: number;
}

export interface DeclineLeadCommand {
    leadId: number;
}
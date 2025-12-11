export enum LeadStatus {
    Pending = 'Pending',
    Accepted = 'Accepted',
    Declined = 'Declined',
}

export interface LeadDto {
    id: number;
    contactFirstName: string;
    dateCreated: string;
    suburb: string;
    category: string;
    description: string;
    
    contactFullName: string;
    contactPhoneNumber: string;
    contactEmail: string;
    
    price: number;
    finalPrice?: number; 
}

export type InvitedLeadDto = LeadDto;
export type AcceptedLeadDto = LeadDto;

export interface AcceptLeadCommand {
    leadId: number;
}

export interface DeclineLeadCommand {
    leadId: number;
}
export enum LeadStatus {
    Pending = 'Pending',
    Accepted = 'Accepted',
    Declined = 'Declined',
}

export interface LeadDto {
    id: number;
    suburb: string;
    category: string;
    description: string;
    price: number;
    dateCreated: string;

    contactFullName: string;
    contactPhoneNumber: string;
    contactEmail: string;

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
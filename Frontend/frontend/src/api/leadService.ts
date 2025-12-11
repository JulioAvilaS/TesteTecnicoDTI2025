// src/api/leadService.ts

import type { 
    InvitedLeadDto, 
    AcceptedLeadDto, 
    AcceptLeadCommand, 
    DeclineLeadCommand 
} from '../types/Lead';

// redirecionar http://backend:8080
const API_BASE_URL = '/api/leads'; 


async function handleResponse<T>(response: Response): Promise<T> {
    if (!response.ok) {
        const errorText = await response.text();
        throw new Error(`API Error: ${response.status} - ${errorText || response.statusText}`);
    }

    const contentType = response.headers.get("content-type");
    if (contentType && contentType.includes("application/json")) {
        return response.json() as Promise<T>;
    }

    return {} as Promise<T>;
}


export const getInvitedLeads = async (): Promise<InvitedLeadDto[]> => {
    const response = await fetch(`${API_BASE_URL}/invited`);
    return handleResponse<InvitedLeadDto[]>(response);
};


export const getAcceptedLeads = async (): Promise<AcceptedLeadDto[]> => {
    const response = await fetch(`${API_BASE_URL}/accepted`);
    return handleResponse<AcceptedLeadDto[]>(response);
};


export const acceptLead = async (command: AcceptLeadCommand): Promise<void> => {
    const response = await fetch(`${API_BASE_URL}/accept`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(command),
    });
    await handleResponse(response); 
};


export const declineLead = async (command: DeclineLeadCommand): Promise<void> => {
    const response = await fetch(`${API_BASE_URL}/decline`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(command),
    });
    await handleResponse(response);
};
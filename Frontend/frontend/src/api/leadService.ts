// src/api/leadService.ts

import type { 
    InvitedLeadDto, 
    AcceptedLeadDto, 
    AcceptLeadCommand, 
    DeclineLeadCommand 
} from '../types/Lead';

const API_BASE_URL = '/leadApi/Lead'; 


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
    const response = await fetch(`${API_BASE_URL}/pending`); 
    
    if (!response.ok) {
        throw new Error('Falha na busca de leads');
    }

    const data = await response.json();

    if (!Array.isArray(data)) {

        

        console.error("A API retornou um objeto em vez de um array:", data);
        return []; 

    }

    return data; 
};


export const getAcceptedLeads = async (): Promise<AcceptedLeadDto[]> => {
    const response = await fetch(`${API_BASE_URL}/accepted`);
    
    const data = await handleResponse<any>(response);

    if (!Array.isArray(data)) {
        console.error("A API de leads aceitos retornou um objeto em vez de um array:", data);
        return []; 
    }

    return data;
};

export const acceptLead = async (leadId: number): Promise<void> => {
    const response = await fetch(`${API_BASE_URL}/${leadId}/accept`, {
        method: 'PUT',
    });
    await handleResponse(response); 
};

export const declineLead = async (leadId: number): Promise<void> => {
    const response = await fetch(`${API_BASE_URL}/${leadId}/decline`, {
        method: 'PUT',
    });
    await handleResponse(response);
};

import React, { useEffect, useState } from 'react';
import LeadCard from './LeadsCard'; 
import { getInvitedLeads, getAcceptedLeads } from '../api/leadService';
import type { InvitedLeadDto, AcceptedLeadDto } from '../types/Lead';

type LeadListProps = {
    isInvitedList: boolean; 
};

const LeadList: React.FC<LeadListProps> = ({ isInvitedList }) => {
    const [leads, setLeads] = useState<(InvitedLeadDto | AcceptedLeadDto)[]>([]); 
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const fetchLeads = async () => {
        setLoading(true);
        setError(null);
        try {
            let data: InvitedLeadDto[] | AcceptedLeadDto[];
            
            if (isInvitedList) {
                data = await getInvitedLeads();
            } else {
                data = await getAcceptedLeads();
            }
            
            setLeads(data);
        } catch (err) {
            setError((err as Error).message);
        } finally {
            setLoading(false);
        }
    };

    
    useEffect(() => {
        fetchLeads();
    }, [isInvitedList]); 

    if (loading) return <p>Loading data...</p>;
    if (error) return <p style={{ color: 'red' }}>Error loading leads: {error}</p>;
    if (leads.length === 0) return <p>No leads in this category.</p>;

    return (
        <div className="lead-list-grid">
            {leads.map(lead => (
                <LeadCard 
                    key={lead.id} 
                    lead={lead} 
                    showActions={isInvitedList} 
                    onActionSuccess={fetchLeads} 
                />
            ))}
        </div>
    );
};

export default LeadList;
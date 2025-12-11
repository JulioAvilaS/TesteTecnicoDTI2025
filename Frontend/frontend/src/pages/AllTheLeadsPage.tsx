import React, { useState } from 'react';
import LeadsInfo from '../components/LeadsInfo'; 
import './AllTheLeadsPage.css';

const TABS = {
    INVITED: 'invited',
    ACCEPTED: 'accepted',
} as const; 

type ViewType = typeof TABS.INVITED | typeof TABS.ACCEPTED;

const AllTheLeadsPage: React.FC = () => {
    const [currentView, setCurrentView] = useState<ViewType>(TABS.INVITED);
    
    const isInvitedList = currentView === TABS.INVITED;

    return (
        <div className="dashboard-container">


            <div className="tab-buttons">
                <button
                    className={isInvitedList ? 'active' : ''}
                    onClick={() => setCurrentView(TABS.INVITED)}
                >
                    Invited
                </button>
                <button
                    className={!isInvitedList ? 'active' : ''}
                    onClick={() => setCurrentView(TABS.ACCEPTED)}
                >
                    Accepted
                </button>
            </div>

            <div className="lead-content">
                <LeadsInfo 
                    isInvitedList={isInvitedList}
                />
            </div>
        </div>
    );
};

export default AllTheLeadsPage;
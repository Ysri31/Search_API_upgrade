#!/bin/bash
systemctl daemon-reload
systemctl start ins-search-api
systemctl enable ins-search-api
systemctl enable nginx
systemctl restart nginx